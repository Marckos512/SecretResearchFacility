namespace Facility;
public enum Health { Healthy, Wounded, Defeated }
public enum Direction { North, South, East, West }
public class Room(string name, string description, bool dark = false)
{
    public string Name { get; } = name;
    public string Description { get; } = description;
    public bool Dark { get; } = dark;
    internal Dictionary<Direction, (Room Room, Door? Door)> Exits { get; } = new();
    internal List<Item> Items { get; } = new();
    internal List<IOpenable> Openables { get; } = new();
    internal List<IInteractable> Interactables { get; } = new();
    internal List<Goblin> Goblins { get; } = new();
    public static Direction Opposite(Direction d) => d switch { Direction.North => Direction.South, Direction.South => Direction.North, Direction.East => Direction.West, _ => Direction.East };
    public void Connect(Direction d, Room other, Door? door = null) {
        if (Exits.ContainsKey(d) || other.Exits.ContainsKey(Opposite(d))) throw new InvalidOperationException("Exit already exists.");
        Exits.Add(d,(other,door)); other.Exits.Add(Opposite(d),(this,door));
        if(door != null) { Openables.Add(door); other.Openables.Add(door); }
    }
    public void Place(Item item) => Items.Add(item);
    public void Place(Goblin goblin) => Goblins.Add(goblin);
    public void Place(IOpenable obj) => Openables.Add(obj);
    public void Place(IInteractable obj) => Interactables.Add(obj);
}
public class Player(Room start) {
    public Room CurrentRoom { get; private set; } = start;
    public Direction? ReturnDirection { get; private set; }
    public Health Condition { get; private set; } = Health.Healthy;
    private readonly List<Item> inventory = new();
    public IReadOnlyList<Item> Inventory => inventory.AsReadOnly();
    public bool Illuminated => !CurrentRoom.Dark || inventory.Concat(CurrentRoom.Items).OfType<Lamp>().Any(l=>l.IsOn);
    public Item? Find(string name) => inventory.FirstOrDefault(i=>Game.Match(i.Name,name));
    public void Defeat() => Condition = Health.Defeated;
    public string TryMove(Direction d) {
        if (!CurrentRoom.Exits.TryGetValue(d,out var exit)) return "No exit in that direction.";
        if (exit.Door is { IsOpen:false }) return $"{exit.Door.Name} is closed.";
        var guard = CurrentRoom.Goblins.FirstOrDefault(g=>g.GuardedExit==d);
        if(guard != null) { Condition = Condition==Health.Healthy ? Health.Wounded : Health.Defeated; return $"{guard.Name} blocks your escape. You are {Condition}."; }
        CurrentRoom=exit.Room; ReturnDirection=Room.Opposite(d); return $"You move {d} to {CurrentRoom.Name}.";
    }
    public string Take(string name) { var item=CurrentRoom.Items.FirstOrDefault(i=>Game.Match(i.Name,name)); if(item==null)return "Item not available to take."; CurrentRoom.Items.Remove(item); inventory.Add(item); return $"Taken: {item.Name}."; }
    public string Drop(string name) { var item=Find(name); if(item==null)return "Item not carried."; inventory.Remove(item); CurrentRoom.Items.Add(item); return $"Dropped: {item.Name}."; }
    public string Heal(Potion potion) { if(!inventory.Contains(potion))return "Potion not carried."; if(Condition!=Health.Wounded)return "Potion not needed."; Condition=Health.Healthy; inventory.Remove(potion); return "You are Healthy. Potion consumed."; }
}
public class Item(string name) {
    public string Name { get; } = name;
    public virtual string TryUse(Player p,string? target) => "This item cannot be used that way.";
}
public sealed class Lamp(string name = "Lamp") : Item(name) {
    public bool IsOn { get; private set; }
    public override string TryUse(Player p,string? target) { if(target!=null)return "Lamp does not accept a target."; IsOn=!IsOn; return IsOn?"Lamp switched on.":"Lamp switched off."; }
}
public sealed class Potion() : Item("Potion") {
    public override string TryUse(Player p,string? target) => target!=null?"Potion does not accept a target.":p.Heal(this);
}
public sealed class Weapon(string name) : Item(name) {
    public override string TryUse(Player p,string? target) { var g=p.CurrentRoom.Goblins.FirstOrDefault(g=>Game.Match(g.Name,target)); if(g==null)return "Specify an available creature target."; p.CurrentRoom.Goblins.Remove(g); if(g.Reward!=null)p.CurrentRoom.Place(g.Reward); return $"{g.Name} defeated and removed. { (g.Reward==null?"":g.Reward.Name+" is now visible.")}"; }
}
public sealed class Goblin(string name,Direction guardedExit,Item? reward=null) { public string Name {get;}=name; public Direction GuardedExit {get;}=guardedExit; public Item? Reward {get;}=reward; }
public interface IOpenable { string Name {get;} string Open(Player p); }
public interface IInteractable { string Name {get;} string Interact(); }
public abstract class Lockable(string name,Item? key) : IOpenable {
    public string Name {get;}=name; public bool IsLocked {get;private set;}=key!=null; public bool IsOpen {get;private set;}
    public string Open(Player p) { if(IsOpen)return $"{Name} is already open."; if(IsLocked && !p.Inventory.Contains(key!))return $"{Name} remains locked: compatible key required."; IsLocked=false; IsOpen=true; OnOpened(p); return $"{Name} opened."; }
    protected abstract void OnOpened(Player p);
}
public sealed class Door(string name,Item? key=null) : Lockable(name,key) { protected override void OnOpened(Player p) {} }
public sealed class TreasureChest(string name,Item key,Item treasure) : Lockable(name,key) { protected override void OnOpened(Player p) => p.CurrentRoom.Place(treasure); }
public sealed class Lever(Room a,Direction d,Room b) : IInteractable {
    public string Name => "Lever";
    public string Interact() { if(a.Exits.ContainsKey(d))return "Lever already activated."; a.Connect(d,b); return "Generator restored. Containment passage enabled."; }
}
