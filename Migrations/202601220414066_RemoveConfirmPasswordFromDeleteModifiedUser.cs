namespace Weather.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveConfirmPasswordFromDeleteModifiedUser : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.DeleteModifiedUsers", "ConfirmPassword");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DeleteModifiedUsers", "ConfirmPassword", c => c.String());
        }
    }
}
