namespace DentalClinicOrm.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Citas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PacienteId = c.Int(nullable: false),
                        DentistaId = c.Int(nullable: false),
                        MotivoId = c.Int(nullable: false),
                        FechaHora = c.DateTime(nullable: false),
                        DuracionMinutos = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Dentistas", t => t.DentistaId, cascadeDelete: true)
                .ForeignKey("dbo.Motivoes", t => t.MotivoId, cascadeDelete: true)
                .ForeignKey("dbo.Pacientes", t => t.PacienteId, cascadeDelete: true)
                .Index(t => t.PacienteId)
                .Index(t => t.DentistaId)
                .Index(t => t.MotivoId);
            
            CreateTable(
                "dbo.Dentistas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Motivoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        DuracionMinimaMinutos = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Pacientes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Citas", "PacienteId", "dbo.Pacientes");
            DropForeignKey("dbo.Citas", "MotivoId", "dbo.Motivoes");
            DropForeignKey("dbo.Citas", "DentistaId", "dbo.Dentistas");
            DropIndex("dbo.Citas", new[] { "MotivoId" });
            DropIndex("dbo.Citas", new[] { "DentistaId" });
            DropIndex("dbo.Citas", new[] { "PacienteId" });
            DropTable("dbo.Pacientes");
            DropTable("dbo.Motivoes");
            DropTable("dbo.Dentistas");
            DropTable("dbo.Citas");
        }
    }
}
