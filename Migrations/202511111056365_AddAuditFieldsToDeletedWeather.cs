namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddAuditFieldsToDeletedWeather : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DeletedWeathers", "CreatedBy", c => c.String());
            AddColumn("dbo.DeletedWeathers", "CreatedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.DeletedWeathers", "ModifiedBy", c => c.String());
            AddColumn("dbo.DeletedWeathers", "ModifiedDate", c => c.DateTime());
            AddColumn("dbo.Weathers", "DeletedBy", c => c.String());
            AddColumn("dbo.Weathers", "DeletedDate", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Weathers", "DeletedDate");
            DropColumn("dbo.Weathers", "DeletedBy");
            DropColumn("dbo.DeletedWeathers", "ModifiedDate");
            DropColumn("dbo.DeletedWeathers", "ModifiedBy");
            DropColumn("dbo.DeletedWeathers", "CreatedDate");
            DropColumn("dbo.DeletedWeathers", "CreatedBy");
        }
    }
}
