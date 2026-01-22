namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddCreatedAndConfirmToDeleteModifiedUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DeleteModifiedUsers", "ConfirmPassword", c => c.String());
            AddColumn("dbo.DeleteModifiedUsers", "CreatedBy", c => c.String());
            AddColumn("dbo.DeleteModifiedUsers", "CreatedDate", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.DeleteModifiedUsers", "CreatedDate");
            DropColumn("dbo.DeleteModifiedUsers", "CreatedBy");
            DropColumn("dbo.DeleteModifiedUsers", "ConfirmPassword");
        }
    }
}
