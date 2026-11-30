using UnityEngine;

public class Enemy : Entity
{
    // [Ben] Chai, I added these fields + Initialize() from the class diagram, my Jeep needed a player to chase
    // [Ben] I didn't add ChasePlayer() yet, Jeep has its own chasing style

    [SerializeField] protected Player player;
    [SerializeField] protected float attackingRange = 4f;
    [SerializeField] protected float damage = 40f;
    public GameObject DeadVFX;

    // [Ben] Call this after spawning an enemy (like in EnemyManager)
    public void Initialize(Player player)
    {
        this.player = player;
    }

    // [Ben] If nobody called Initialize() it finds the Player by itself, so enemies still work in test scenes

    protected override void Start()
    {
        base.Start();
        if (player == null) player = FindAnyObjectByType<Player>();
    }

    protected virtual void OnEnable()
    {
        GameManager.OnGameStateChanged += HandleGameStateChanged;
    }

    protected virtual void OnDisable()
    {
        GameManager.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        isActive = (newState == GameState.Playing);
    }

    protected override void OnDead()
    {
        if (!isActive || isDead) return;
        Instantiate(DeadVFX, transform.position, Quaternion.identity);
        base.OnDead();
    }
}
