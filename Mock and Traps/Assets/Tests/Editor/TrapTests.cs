using UnityEngine;
using NSubstitute;
using NUnit.Framework;

public class TrapTests {
    [Test] 
    public void PlayerEntering_PlayerTargetingTrap_ReducesHealthByOne() {
        TrapInternal trap = new TrapInternal();
        ICharacterMover player = Substitute.For<ICharacterMover>();
        player.IsPlayer.Returns(true);

        trap.HandleCharacterEnter(player, TrapType.Player);
        Assert.AreEqual(-1, player.Health);
    }
    
    [Test] 
    public void NPCEntering_NPCTargetingTrap_ReducesHealthByOne() {
        TrapInternal trap = new TrapInternal();
        ICharacterMover player = Substitute.For<ICharacterMover>();

        trap.HandleCharacterEnter(player, TrapType.NPC);
        Assert.AreEqual(-1, player.Health);
    }
}
