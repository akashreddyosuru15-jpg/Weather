namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RenamePhoneNumberToContactNumber : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Users", "ContactNumber", c => c.String(nullable: false, maxLength: 10));
            DropColumn("dbo.Users", "PhoneNumber");
        }

        public override void Down()
        {
            AddColumn("dbo.Users", "PhoneNumber", c => c.String(nullable: false, maxLength: 10));
            DropColumn("dbo.Users", "ContactNumber");
        }
    }
}
