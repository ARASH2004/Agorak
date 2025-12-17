
using Domain.Houses;
using Domain.Shared;
using Domain.Users;


namespace Domain.Shares;

public class Share:BaseEntity
{
    public Share(Guid UserId, Guid HousId, decimal BuyedPrice)
    {
        Guard();
        this.UserId = UserId;
        this.HousId = HousId;
        this.BuyedPrice = BuyedPrice;
        this.IsForSell = false;
    }

    public Guid UserId { get;private set; }
    public User User { get; private set; }
    public Guid HousId { get; private set; }
    public Hous Hous { get; private set; }
    public decimal BuyedPrice { get; private set; }
    public decimal SellPreice { get; private set; }
    public bool IsForSell { get; private set; }
    public void SetForSell (decimal SellPrice)
    {
        this.SellPreice = SellPrice;
        this.IsForSell = true;
        this.UpdatedAt= DateTime.Now;
    }
    public void UpdateSellPrice(double SellPrice)
    {
        if(IsForSell is not true)
        {
            throw new ArgumentOutOfRangeException("This share isn't set for sell first set it for sell");
        }
        this.SellPreice = SellPreice;
    }
    public void SellShare(Guid UserId ,decimal Price)
    {
        this.UserId = UserId;
        this.BuyedPrice= Price;
        this.UpdatedAt= DateTime.Now;
    }
    private  void Guard()
    {
        var Hous = this.Hous;
        if(Hous.AvailableShares == 0)
        {
            throw new ArgumentNullException("this hous doesnt have any Share");
        }
    }
}
