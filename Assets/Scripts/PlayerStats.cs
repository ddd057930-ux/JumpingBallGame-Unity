using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    public float baseDamage = 10f;
    public float baseSpeed = 8f;
    public float baseJumpForce = 6.5f;

    [Header("Shop Upgrade Bonuses")]
    public float damageBonus = 0f;
    public float speedBonus = 0f;
    public float jumpBonus = 0f;

    public float TotalDamage => baseDamage + damageBonus;
    public float TotalSpeed => baseSpeed + speedBonus;
    public float TotalJumpForce => baseJumpForce + jumpBonus;

    public void RecalculateStats()
    {
        BallController ball = GetComponent<BallController>();
        if (ball != null)
        {
            ball.moveSpeed = TotalSpeed;
            ball.jumpForce = TotalJumpForce;
        }

        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.walkSpeed = TotalSpeed;
            pc.runSpeed = TotalSpeed * 1.4f;
            pc.jumpForce = TotalJumpForce;
        }
    }
}
