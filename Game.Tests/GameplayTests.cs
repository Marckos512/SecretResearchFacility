using Facility;
using Xunit;
public class GameplayTests {
    static Game Run(params string[] commands){var g=new Game(new StringWriter());foreach(var c in commands)g.Step(c);return g;}
    [Fact] public void DarkRetreat()=>Assert.Equal("Main Corridor",Run("GO NORTH","GO EAST","GO WEST").Player.CurrentRoom.Name);
    [Fact] public void GruePrecedence()=>Assert.Equal(Health.Defeated,Run("GO NORTH","GO EAST","DROP MISSING").Player.Condition);
    [Fact] public void MalformedSafe()=>Assert.False(Run("GO NORTH","GO EAST","LOOK EXTRA","FLY NORTH").Ended);
    [Fact] public void LampDropPreservesLight()=>Assert.True(Run("TAKE LAMP","USE LAMP","GO NORTH","GO EAST","DROP LAMP","LOOK").Player.Illuminated);
    [Fact] public void LockedDoorBlocks()=>Assert.Equal("Main Corridor",Run("GO NORTH","OPEN SECURITY DOOR","GO NORTH").Player.CurrentRoom.Name);
    [Fact] public void PotionHealthyRetained()=>Assert.NotNull(Run("TAKE POTION","USE POTION").Player.Find("Potion"));
    [Fact] public void InventoryTransfer()=>Assert.Null(Run("TAKE ACCESS BADGE","DROP ACCESS BADGE").Player.Find("Access Badge"));
    static readonly string[] Route=["TAKE LAMP","TAKE POTION","USE LAMP","GO NORTH","OPEN MAINTENANCE DOOR","GO WEST","GO NORTH","TAKE SECURITY KEY","INTERACT LEVER","GO SOUTH","GO EAST","OPEN SECURITY DOOR","GO NORTH","TAKE PROTOTYPE PULSE WEAPON","GO SOUTH","GO EAST","GO NORTH"];
    [Fact] public void GoblinDefeat()=>Assert.Equal(Health.Defeated,Run([..Route,"GO SOUTH","GO SOUTH"]).Player.Condition);
    [Fact] public void Victory(){var g=Run([..Route,"GO SOUTH","USE POTION","USE PROTOTYPE PULSE WEAPON ON EL CHUPACABRAS","GO SOUTH","GO NORTH","TAKE CHEST KEY","OPEN TREASURE CHEST","TAKE TREASURE"]);Assert.True(g.Won);Assert.Equal(Health.Healthy,g.Player.Condition);Assert.NotNull(g.Player.Find("Chest Key"));Assert.NotNull(g.Player.Find("Security Key"));}
    [Fact] public void QuitSafe()=>Assert.True(Run("GO NORTH","GO EAST","QUIT").Quit);
}
