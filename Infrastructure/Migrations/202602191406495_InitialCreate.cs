namespace Infrastructure2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Autors",
                c => new
                    {
                        AutorId = c.Int(nullable: false, identity: true),
                        NombreCompleto = c.String(nullable: false, maxLength: 200),
                        FechaNacimiento = c.DateTime(nullable: false),
                        CiudadProcedencia = c.String(nullable: false, maxLength: 120),
                        CorreoElectronico = c.String(nullable: false, maxLength: 150),
                    })
                .PrimaryKey(t => t.AutorId);
            
            CreateTable(
                "dbo.Libroes",
                c => new
                    {
                        LibroId = c.Int(nullable: false, identity: true),
                        Titulo = c.String(nullable: false, maxLength: 250),
                        Anio = c.Int(nullable: false),
                        Genero = c.String(nullable: false, maxLength: 80),
                        NumeroPaginas = c.Int(nullable: false),
                        AutorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LibroId)
                .ForeignKey("dbo.Autors", t => t.AutorId)
                .Index(t => t.AutorId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Libroes", "AutorId", "dbo.Autors");
            DropIndex("dbo.Libroes", new[] { "AutorId" });
            DropTable("dbo.Libroes");
            DropTable("dbo.Autors");
        }
    }
}
