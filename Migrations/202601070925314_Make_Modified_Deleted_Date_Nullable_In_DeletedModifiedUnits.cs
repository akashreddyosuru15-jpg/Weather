namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Make_Modified_Deleted_Date_Nullable_In_DeletedModifiedUnits : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DeletedModifiedUnits", "DeletedDate", c => c.DateTime());
        }

        public override void Down()
        {
            AlterColumn("dbo.DeletedModifiedUnits", "DeletedDate", c => c.DateTime(nullable: false));
        }
    }
}
