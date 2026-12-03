using UnityEngine;
using TMPro;

public class Player : MonoBehaviour, ICharacterMover {
    public int Health { get; set; }

    [SerializeField] private float speed = 50;
    public float Speed {
        get => speed;
        set {
            speed = value;
        }
    }

    [SerializeField] private bool isPlayer;
    public bool IsPlayer => isPlayer;

    [SerializeField] private TMP_Text statsLabel;

    private CharacterController characterController;

    void Awake() {
        characterController = GetComponent<CharacterController>();
    }

    void Update() {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        characterController.Move(new Vector3(horizontal, 0 , vertical) / speed);
        
    }

    private void OnGUI() {
        statsLabel.text = "Health: " + Health.ToString() + "\nSpeed: " + speed.ToString();
    }
}
