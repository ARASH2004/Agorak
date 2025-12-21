using Domain.Houses.Enums;
using Domain.Shared;
using Domain.Shares;

namespace Domain.Houses
{
    public  class Hous:BaseEntity
    {
        public string Name { get;private set; }
        public List<decimal> Prices { get;private set; }=new List<decimal>();
        public HousStatus Status { get; private set; }
        public string City { get; private set; }
        public string Region { get; private set; }
        public string Location { get;private set; }
        public int AvailableShares { get; private set; }
        public IEnumerable<Share> Shares { get; private set; }
        public Hous(string Name,decimal Price,string Location,int AvailableShares,HousStatus Status,string City,string Region)
        {
            this.Region=Region;
            this.City=City;
            this.Name = Name;
            this.Prices.Add(Price);
            this.Location = Location;
            this.AvailableShares = AvailableShares;
            this.Status = Status;
        }
        private Hous() { }
        public void ReduceAvailableSHare(int Count)
        {
            this.AvailableShares -= Count;
            this.UpdatedAt = DateTime.Now;
        } 
        public void UpdateStatus (HousStatus Status)
        {
            this.Status = Status;
            this.UpdatedAt = DateTime.Now;
        }

        public void UpdatePrice(decimal Price)
        {
            this.Prices.Add(Price);
        }
        public decimal GetPricePerBrick()
        {
            int totalShares = GetTotalShares();

            if (totalShares == 0)
                throw new InvalidOperationException("Cannot calculate price per brick: total shares is zero.");

            if (this.Prices == null || !this.Prices.Any())
                throw new InvalidOperationException("Cannot calculate price per brick: no prices available.");

            decimal lastPrice = this.Prices.Last();
            return lastPrice / totalShares;
        }

        public int GetTotalShares()
        {
            return this.AvailableShares + (this.Shares?.Count() ?? 0);
        }


    }
}
