using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.Migrations
{
    /// <inheritdoc />
    public partial class SeedPatientData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Patient (Name, DoctorId) values ('John', 1);insert into Patient (Name, DoctorId) values ('Carter', 1);insert into Patient (Name, DoctorId) values ('James', 1);insert into Patient (Name, DoctorId) values ('Wilson', 1);insert into Patient (Name, DoctorId) values ('Emma', 1);insert into Patient (Name, DoctorId) values ('Clark', 1);insert into Patient (Name, DoctorId) values ('Daniel', 1);insert into Patient (Name, DoctorId) values ('Miller', 1);insert into Patient (Name, DoctorId) values ('Ava', 1);insert into Patient (Name, DoctorId) values ('Thompson', 1);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Patient");
        }
    }
}
