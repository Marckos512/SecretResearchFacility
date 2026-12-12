namespace Facility;
public interface ICommand { string Verb {get;} bool Valid(string arg); void Execute(Game game,string arg); }
public abstract class Command(string verb) : ICommand {
    public string Verb {get;}=verb;
    public abstract bool Valid(string arg);
    public abstract void Execute(Game game,string arg);
}
public sealed class GoCommand() : Command("GO") {
    public override bool Valid(string arg)=>arg.Length>0 && !arg.Contains(' ');
    public override void Execute(Game game,string arg) { if(!Game.TryDirection(arg,out var d)){game.Say("Unsupported direction.");return;} var before=game.Player.CurrentRoom; game.Say(game.Player.TryMove(d)); if(before!=game.Player.CurrentRoom)game.Look(); }
}
public sealed class UseCommand() : Command("USE") {
    public static string[] Parts(string arg)=>System.Text.RegularExpressions.Regex.Split(arg,@"\bON\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase).Select(s=>s.Trim()).ToArray();
    public override bool Valid(string arg) { var parts=Parts(arg); return parts.Length<=2 && parts.All(s=>s.Length>0); }
    public override void Execute(Game game,string arg) { var parts=Parts(arg); var item=game.Player.Find(parts[0]); game.Say(item==null?"Item not carried.":item.TryUse(game.Player,parts.Length==2?parts[1]:null)); }
}
public sealed class SimpleCommand(string verb,bool needsArgument,Action<Game,string> action) : Command(verb) {
    public override bool Valid(string arg)=>needsArgument?arg.Length>0:arg.Length==0;
    public override void Execute(Game game,string arg)=>action(game,arg);
}
public sealed class Game {
    public Player Player {get;}
    public Item Treasure {get;}
    public bool Quit {get;private set;}
    public bool Won => Player.Inventory.Contains(Treasure);
    public bool Ended => Quit || Won || Player.Condition==Health.Defeated;
    private readonly TextWriter output;
    private readonly Dictionary<string,ICommand> commands;
    public Game(TextWriter output) {
        this.output=output;
        var checkpoint=new Room("Security Checkpoint","Flickering white lights, rusted lockers, a red emergency radio and bloodstained documents. A medical kit and portable lamp lie nearby.");
        var corridor=new Room("Main Corridor","Red alarms, smoke, scratched walls and damaged ventilation. A facility map hangs beside a danger sign.");
        var armory=new Room("Security Armory","Dim red lighting reveals overturned weapon racks and a fallen officer behind a damaged barricade.");
        var lab=new Room("Research Laboratory","Rusted experimental capsules surround scattered papers. Three dead scientists hang at the back. A research report identifies Subject 001, created using pig and sheep genetics to fight a deadly disease.",true);
        var tunnels=new Room("Maintenance Tunnels","Rusted pipes, leaking water and exposed cables. Deep scratches mark the walls.");
        var generator=new Room("Power Generator","A backup generator, damaged cages, a maintenance toolbox and a power lever.");
        var containment=new Room("Experimental Containment","Red emergency lights reveal shattered glass and an open containment enclosure.");
        var securityKey=new Item("Security Key"); var chestKey=new Item("Chest Key"); Treasure=new Item("Treasure");
        checkpoint.Connect(Direction.North,corridor); corridor.Connect(Direction.North,armory,new Door("Security Door",securityKey)); corridor.Connect(Direction.West,tunnels,new Door("Maintenance Door")); corridor.Connect(Direction.East,lab); tunnels.Connect(Direction.North,generator);
        checkpoint.Place(new Lamp()); checkpoint.Place(new Lamp("Backup Lamp")); checkpoint.Place(new Potion()); checkpoint.Place(new Item("Access Badge")); generator.Place(securityKey); generator.Place(new Lever(lab,Direction.North,containment)); armory.Place(new Weapon("Prototype Pulse Weapon")); containment.Place(new Goblin("El Chupacabras",Direction.South,chestKey)); containment.Place(new TreasureChest("Treasure Chest",chestKey,Treasure));
        Player=new Player(checkpoint);
        ICommand[] all=[new GoCommand(),new UseCommand(),new SimpleCommand("LOOK",false,(g,a)=>g.Look()),new SimpleCommand("TAKE",true,(g,a)=>g.Say(g.Player.Take(a))),new SimpleCommand("DROP",true,(g,a)=>g.Say(g.Player.Drop(a))),new SimpleCommand("INVENTORY",false,(g,a)=>g.Say("Inventory: "+string.Join(", ",g.Player.Inventory.Select(i=>i.Name)))),new SimpleCommand("OPEN",true,(g,a)=>g.Say(g.Player.CurrentRoom.Openables.FirstOrDefault(o=>Match(o.Name,a))?.Open(g.Player)??"No matching openable object.")),new SimpleCommand("INTERACT",true,(g,a)=>g.Say(g.Player.CurrentRoom.Interactables.FirstOrDefault(o=>Match(o.Name,a))?.Interact()??"No matching interactive object.")),new SimpleCommand("QUIT",false,(g,a)=>{g.Quit=true;g.Say("Game ended voluntarily.");})];
        commands=all.ToDictionary(c=>c.Verb,StringComparer.OrdinalIgnoreCase);
    }
    public static bool Match(string? a,string? b)=>string.Equals(a,b,StringComparison.OrdinalIgnoreCase);
    public static bool TryDirection(string s,out Direction d) { foreach(var v in Enum.GetValues<Direction>())if(Match(s,v.ToString())){d=v;return true;} d=default;return false; }
    public void Say(string s)=>output.WriteLine(s);
    public void Look() { var r=Player.CurrentRoom; if(!Player.Illuminated){Say("It is completely dark. Something is moving nearby.");return;} Say($"{r.Name}: {r.Description}"); Say("Exits: "+string.Join(", ",r.Exits.Select(e=>$"{e.Key}"+(e.Value.Door is {IsOpen:false} door?$" ({door.Name}: closed)":"")))); Say("Items: "+string.Join(", ",r.Items.Select(i=>i.Name))); foreach(var o in r.Openables)Say(o.Name+(o is Lockable l?$" ({(l.IsOpen?"open":l.IsLocked?"locked":"closed")})":"")); foreach(var o in r.Interactables)Say(o.Name); foreach(var g in r.Goblins)Say($"{g.Name} guards {g.GuardedExit}."); }
    public void Step(string input) {
        if(Ended)return;
        var words=input.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries); if(words.Length==0){Say("Enter a command.");return;} var arg=string.Join(" ",words.Skip(1));
        if(!commands.TryGetValue(words[0],out var command)||!command.Valid(arg)){Say("Unknown or malformed command.");return;}
        bool retreat=Match(command.Verb,"GO")&&TryDirection(arg,out var d)&&Player.ReturnDirection==d;
        bool relight=Match(command.Verb,"USE")&&UseCommand.Parts(arg).Length==1&&Player.Find(arg) is Lamp {IsOn:false};
        if(!Player.Illuminated&&!retreat&&!relight&&!Match(command.Verb,"QUIT")){Player.Defeat();Say($"As you attempt {command.Verb}, the Grue strikes from the darkness. Defeated.");return;}
        command.Execute(this,arg); if(Won)Say("VICTORY: Experimental prototype recovered."); if(Player.Condition==Health.Defeated)Say("GAME OVER: Defeated.");
    }
}
public static class Program {
    public static void Main() { var game=new Game(Console.Out); Console.WriteLine("SECRET RESEARCH FACILITY — Recover the experimental prototype.\nGO, LOOK, TAKE, DROP, USE, OPEN, INTERACT, INVENTORY, QUIT"); game.Look(); while(!game.Ended){Console.Write("> ");var line=Console.ReadLine();if(line==null)break;game.Step(line);} }
}
