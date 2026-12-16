namespace Infrastructure.Data;

using LinqToDB;
using LinqToDB.Data;
using Infrastructure.Entities;

public class AppDbConnection : DataConnection
{
    public AppDbConnection(DataOptions<AppDbConnection> options) : base(options.Options)
    {

    }

    public ITable<User> Users => this.GetTable<User>();
    public ITable<HolidayRequest> HolidayRequests => this.GetTable<HolidayRequest>();
    public ITable<PublicHoliday> PublicHolidays => this.GetTable<PublicHoliday>();
    public ITable<RuleParameter> RuleParameters => this.GetTable<RuleParameter>();
    public ITable<Payout> Payouts => this.GetTable<Payout>();
}
