namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddOTP : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Users", "OTP", c => c.String());
            AddColumn("dbo.Users", "OTPExpiry", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.Users", "OTPExpiry");
            DropColumn("dbo.Users", "OTP");
        }
    }
}
