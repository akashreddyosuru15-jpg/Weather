namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddUserDetailsToUsers : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Users", "UserName", c => c.String(nullable: false, maxLength: 100));
            AddColumn("dbo.Users", "PhoneNumber", c => c.String(nullable: false, maxLength: 10));
            AddColumn("dbo.Users", "Email", c => c.String(nullable: false, maxLength: 100));
        }

        public override void Down()
        {
            DropColumn("dbo.Users", "Email");
            DropColumn("dbo.Users", "PhoneNumber");
            DropColumn("dbo.Users", "UserName");
        }
    }
}
