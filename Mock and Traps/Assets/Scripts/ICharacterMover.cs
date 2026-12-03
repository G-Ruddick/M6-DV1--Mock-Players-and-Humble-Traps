public interface ICharacterMover {
    int Health { get; set; }
    float Speed { get; set; }
    bool IsPlayer { get; }
}
