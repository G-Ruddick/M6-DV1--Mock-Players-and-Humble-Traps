using UnityEngine;

public class Trap : MonoBehaviour {
    [SerializeField] private TrapType trapType;

    private TrapInternal trap;

    private void Awake() {
        trap = new TrapInternal();
    }

    private void OnTriggerEnter(Collider other) {
        var characterMover = other.GetComponent<ICharacterMover>();
        characterMover.Health--;

        trap.HandleCharacterEnter(characterMover, trapType);
    }
}

public enum TrapType { Player, NPC }

public class TrapInternal {
    public void HandleCharacterEnter(ICharacterMover characterMover, TrapType trapType) {
        if (characterMover.IsPlayer) {
            if (trapType == TrapType.Player) {
                characterMover.Health--;
            }
        }
        else {
            if (trapType == TrapType.NPC) {
                characterMover.Health--;
            }
        }
    }
}
