public class HeroMediator
{
    // 私有持有 Hero 的核心属性模块，外界无法直接触及
    private HeroStats stats;
    private HeroHealth health;

    // 构造函数：在实例化中介者时，强制注入具体的属性模块引用
    public HeroMediator(HeroStats stats, HeroHealth health)
    {
        this.stats = stats;
        this.health = health;
    }
    
    // 对外提供的属性调整接口
    // 外界想改属性，只能通过这个方法，完全不知道 HeroStats 的存在
    public void ChangeStats(int changeAmount)
    {
        stats.AdjustStats(changeAmount);
    }
    
    // 对外提供的恢复生命值接口
    public void Heal(int healAmount)
    {
        health.Heal(healAmount);
    }
    
    // 对外提供的承受伤害接口
    public void Damage(int damageAmount)
    {
        health.TakeDamage(damageAmount);
    }
}