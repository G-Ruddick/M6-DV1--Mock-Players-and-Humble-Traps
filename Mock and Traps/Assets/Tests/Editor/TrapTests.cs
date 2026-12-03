using UnityEngine;
using NSubstitute;
using NUnit.Framework;

public class TrapTests {
    [Test] 
    public void PlayerEntering_PlayerTargetingTrap_IncreasesHealthByOne() {
        TrapInternal trap = new TrapInternal();
        ICharacterMover player = Substitute.For<ICharacterMover>();
        player.IsPlayer.Returns(true);

        trap.HandleCharacterEnter(player, TrapType.Player);
        Assert.AreEqual(1, player.Health);
    }
    
    [Test] 
    public void NPCEntering_NPCTargetingTrap_ReducesHealthByOne() {
        TrapInternal trap = new TrapInternal();
        ICharacterMover player = Substitute.For<ICharacterMover>();

        trap.HandleCharacterEnter(player, TrapType.NPC);
        Assert.AreEqual(-1, player.Health);
    }
    
    [Test] 
    public void SpikeEntering_SpikeTargetingTrap_ReducesHealthByTen() {
        TrapInternal trap = new TrapInternal();
        ICharacterMover player = Substitute.For<ICharacterMover>();

        trap.HandleCharacterEnter(player, TrapType.Spike);
        Assert.AreEqual(-10, player.Health);
    }
    
    [Test] 
    public void VinesEntering_VinesTargetingTrap_DoubleSpeed() {
        TrapInternal trap = new TrapInternal();
        ICharacterMover player = Substitute.For<ICharacterMover>();
        player.Speed.Returns(50f);

        trap.HandleCharacterEnter(player, TrapType.Vines);
        Assert.AreEqual(100, player.Speed);
    }

    [Test] 
    public void ResetEntering_ResetTargetingTrap_SetHealthToZero_SetSpeedToFifty() {
        TrapInternal trap = new TrapInternal();
        ICharacterMover player = Substitute.For<ICharacterMover>();

        trap.HandleCharacterEnter(player, TrapType.Reset);
        Assert.AreEqual(50, player.Speed);
        Assert.AreEqual(0, player.Health);
    }
}
