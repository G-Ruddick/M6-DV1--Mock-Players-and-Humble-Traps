using UnityEngine;

public class Trap : MonoBehaviour {
    [SerializeField] private TrapType trapType;

    private TrapInternal trap;

    private void Awake() {
        trap = new TrapInternal();
    }

    private void OnTriggerEnter(Collider other) {
        var characterMover = other.GetComponent<ICharacterMover>();

        trap.HandleCharacterEnter(characterMover, trapType);
    }
}

public enum TrapType { Player, NPC, Spike, Vines, Reset }

public class TrapInternal {
    public void HandleCharacterEnter(ICharacterMover characterMover, TrapType trapType) {
        if (characterMover.IsPlayer) {
            if (trapType == TrapType.Player) {
                characterMover.Health++;
                return;
            }
        }

        if (trapType == TrapType.NPC) {
            characterMover.Health--;
            return;
        }

        if (trapType == TrapType.Spike) {
            characterMover.Health -= 10;
            return;
        }
       
        if (trapType == TrapType.Reset) {
            characterMover.Health = 0;
            characterMover.Speed = 50;
            return;
        }

        characterMover.Speed *= 2;
    }
}
