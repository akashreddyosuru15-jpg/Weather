namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MakeDeletedDateNullable1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DeletedModifiedWeathers", "DeletedDate", c => c.DateTime());
        }

        public override void Down()
        {
            AlterColumn("dbo.DeletedModifiedWeathers", "DeletedDate", c => c.DateTime(nullable: false));
        }
    }
}
