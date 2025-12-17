using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace academia.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "estilo_danza",
                columns: table => new
                {
                    id_estilo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre_esti = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    nivel_dificultad = table.Column<string>(type: "text", nullable: false),
                    edad_minima = table.Column<int>(type: "integer", nullable: true),
                    edad_maxima = table.Column<int>(type: "integer", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    precio_base = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_estilo_danza", x => x.id_estilo);
                });

            migrationBuilder.CreateTable(
                name: "estudiante",
                columns: table => new
                {
                    id_alumno = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellido = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    fecha_nacimiento_alu = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    genero = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    condiciones_med_alu = table.Column<string>(type: "text", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_estudiante", x => x.id_alumno);
                });

            migrationBuilder.CreateTable(
                name: "persona",
                columns: table => new
                {
                    id_persona = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellido = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: true),
                    correo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    tipo_persona = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    contraseña = table.Column<string>(type: "text", nullable: true),
                    fecha_nacimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    genero = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    direccion = table.Column<string>(type: "text", nullable: true),
                    cedula = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    condiciones_medicas = table.Column<string>(type: "text", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_persona", x => x.id_persona);
                });

            migrationBuilder.CreateTable(
                name: "cobro",
                columns: table => new
                {
                    id_cobro = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    monto = table.Column<decimal>(type: "numeric", nullable: false),
                    fecha_pago = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_vencimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    metodo_pago = table.Column<string>(type: "text", nullable: true),
                    mes_correspondiente = table.Column<string>(type: "text", nullable: false),
                    estado_cobro = table.Column<string>(type: "text", nullable: false),
                    observaciones = table.Column<string>(type: "text", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    id_alumno = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cobro", x => x.id_cobro);
                    table.ForeignKey(
                        name: "fk_cobro_estudiante_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "estudiante",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "representante",
                columns: table => new
                {
                    id_repre = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellido = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: true),
                    correo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    parentesco = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    id_alumno = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_representante", x => x.id_repre);
                    table.ForeignKey(
                        name: "fk_representante_estudiante_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "estudiante",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "estado",
                columns: table => new
                {
                    id_estado = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    id_persona = table.Column<int>(type: "integer", nullable: true),
                    no_asisto = table.Column<bool>(type: "boolean", nullable: false),
                    retirado = table.Column<bool>(type: "boolean", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_estado", x => x.id_estado);
                    table.ForeignKey(
                        name: "fk_estado_persona_id_persona",
                        column: x => x.id_persona,
                        principalTable: "persona",
                        principalColumn: "id_persona");
                });

            migrationBuilder.CreateTable(
                name: "profesor",
                columns: table => new
                {
                    id_profesor = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellido = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: true),
                    correo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    especialidad = table.Column<string>(type: "text", nullable: true),
                    fecha_contrato = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    salario_base = table.Column<decimal>(type: "numeric", nullable: true),
                    contraseña = table.Column<string>(type: "text", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    id_persona = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profesor", x => x.id_profesor);
                    table.ForeignKey(
                        name: "fk_profesor_persona_id_persona",
                        column: x => x.id_persona,
                        principalTable: "persona",
                        principalColumn: "id_persona",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "clase",
                columns: table => new
                {
                    id_clase = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre_clase = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    dia_semana = table.Column<string>(type: "text", nullable: false),
                    hora = table.Column<TimeSpan>(type: "interval", nullable: false),
                    duracion_minutos = table.Column<int>(type: "integer", nullable: false),
                    capacidad_max = table.Column<int>(type: "integer", nullable: false),
                    precio_mensu_clas = table.Column<decimal>(type: "numeric", nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    id_profesor = table.Column<int>(type: "integer", nullable: false),
                    id_estilo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clase", x => x.id_clase);
                    table.ForeignKey(
                        name: "fk_clase_estilo_danza_id_estilo",
                        column: x => x.id_estilo,
                        principalTable: "estilo_danza",
                        principalColumn: "id_estilo",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_clase_profesor_id_profesor",
                        column: x => x.id_profesor,
                        principalTable: "profesor",
                        principalColumn: "id_profesor",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "asistencia",
                columns: table => new
                {
                    id_asist = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha_asis = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado_asis = table.Column<string>(type: "text", nullable: false),
                    observaciones = table.Column<string>(type: "text", nullable: true),
                    registrada_por = table.Column<int>(type: "integer", nullable: true),
                    id_alumno = table.Column<int>(type: "integer", nullable: false),
                    id_clase = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asistencia", x => x.id_asist);
                    table.ForeignKey(
                        name: "fk_asistencia_clase_id_clase",
                        column: x => x.id_clase,
                        principalTable: "clase",
                        principalColumn: "id_clase",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_asistencia_estudiante_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "estudiante",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_asistencia_persona_registrada_por",
                        column: x => x.registrada_por,
                        principalTable: "persona",
                        principalColumn: "id_persona");
                });

            migrationBuilder.CreateTable(
                name: "inscripcion",
                columns: table => new
                {
                    id_insc = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha_insc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado = table.Column<string>(type: "text", nullable: false),
                    fecha_baja = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    motivo_baja = table.Column<string>(type: "text", nullable: true),
                    id_alumno = table.Column<int>(type: "integer", nullable: false),
                    id_clase = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inscripcion", x => x.id_insc);
                    table.ForeignKey(
                        name: "fk_inscripcion_clase_id_clase",
                        column: x => x.id_clase,
                        principalTable: "clase",
                        principalColumn: "id_clase",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_inscripcion_estudiante_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "estudiante",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_asistencia_id_alumno",
                table: "asistencia",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "ix_asistencia_id_clase",
                table: "asistencia",
                column: "id_clase");

            migrationBuilder.CreateIndex(
                name: "ix_asistencia_registrada_por",
                table: "asistencia",
                column: "registrada_por");

            migrationBuilder.CreateIndex(
                name: "ix_clase_id_estilo",
                table: "clase",
                column: "id_estilo");

            migrationBuilder.CreateIndex(
                name: "ix_clase_id_profesor",
                table: "clase",
                column: "id_profesor");

            migrationBuilder.CreateIndex(
                name: "ix_cobro_id_alumno",
                table: "cobro",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "ix_estado_id_persona",
                table: "estado",
                column: "id_persona");

            migrationBuilder.CreateIndex(
                name: "ix_inscripcion_id_alumno",
                table: "inscripcion",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "ix_inscripcion_id_clase",
                table: "inscripcion",
                column: "id_clase");

            migrationBuilder.CreateIndex(
                name: "ix_persona_correo",
                table: "persona",
                column: "correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_profesor_id_persona",
                table: "profesor",
                column: "id_persona");

            migrationBuilder.CreateIndex(
                name: "ix_representante_correo",
                table: "representante",
                column: "correo");

            migrationBuilder.CreateIndex(
                name: "ix_representante_id_alumno",
                table: "representante",
                column: "id_alumno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asistencia");

            migrationBuilder.DropTable(
                name: "cobro");

            migrationBuilder.DropTable(
                name: "estado");

            migrationBuilder.DropTable(
                name: "inscripcion");

            migrationBuilder.DropTable(
                name: "representante");

            migrationBuilder.DropTable(
                name: "clase");

            migrationBuilder.DropTable(
                name: "estudiante");

            migrationBuilder.DropTable(
                name: "estilo_danza");

            migrationBuilder.DropTable(
                name: "profesor");

            migrationBuilder.DropTable(
                name: "persona");
        }
    }
}
