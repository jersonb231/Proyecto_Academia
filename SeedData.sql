-- Script para agregar datos iniciales a la base de datos de la academia (PostgreSQL)
-- IMPORTANTE: Todas las contraseñas de prueba son "123456" (hasheadas con BCrypt)
-- Hash correcto: $2a$12$3NPl6vAvInuxUMOIYSCaCOmFBvTILuBgXVqjc9S/HAX.fQJ4Ozpam

-- Limpiar datos existentes (en orden correcto para evitar errores de FK)
DELETE FROM asistencia;
DELETE FROM cobro;
DELETE FROM representante;
DELETE FROM inscripcion;
DELETE FROM clase;
DELETE FROM profesor;
DELETE FROM estudiante;
DELETE FROM persona;
DELETE FROM estilo_danza;

-- Reiniciar secuencias (solo las que existen)
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'estilo_danza_id_estilo_seq') THEN
        ALTER SEQUENCE estilo_danza_id_estilo_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'persona_id_persona_seq') THEN
        ALTER SEQUENCE persona_id_persona_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'profesor_id_profesor_seq') THEN
        ALTER SEQUENCE profesor_id_profesor_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'estudiante_id_alumno_seq') THEN
        ALTER SEQUENCE estudiante_id_alumno_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'clase_id_clase_seq') THEN
        ALTER SEQUENCE clase_id_clase_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'inscripcion_id_inscripcion_seq') THEN
        ALTER SEQUENCE inscripcion_id_inscripcion_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'representante_id_repre_seq') THEN
        ALTER SEQUENCE representante_id_repre_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'cobro_id_cobro_seq') THEN
        ALTER SEQUENCE cobro_id_cobro_seq RESTART WITH 1;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_sequences WHERE sequencename = 'asistencia_id_asistencia_seq') THEN
        ALTER SEQUENCE asistencia_id_asistencia_seq RESTART WITH 1;
    END IF;
END $$;

-- 1. Insertar estilos de danza
INSERT INTO estilo_danza (nombre_esti, descripcion, nivel_dificultad, edad_minima, edad_maxima, activo, precio_base) VALUES 
('Salsa', 'Baile latino lleno de energía y pasión', 'Principiante', 12, NULL, true, 2500.00),
('Bachata', 'Baile romántico originario de República Dominicana', 'Principiante', 14, NULL, true, 2800.00),
('Merengue', 'Baile tradicional dominicano de ritmo alegre', 'Principiante', 10, NULL, true, 2300.00),
('Reggaeton', 'Baile urbano moderno con movimientos dinámicos', 'Intermedio', 13, NULL, true, 2200.00),
('Hip Hop', 'Danza urbana con estilo libre y expresivo', 'Intermedio', 8, NULL, true, 3000.00),
('Ballet', 'Danza clásica que desarrolla técnica y elegancia', 'Principiante', 5, NULL, true, 3500.00),
('Kizomba', 'Baile sensual de origen africano', 'Intermedio', 16, NULL, true, 2900.00),
('Tango', 'Baile argentino apasionado y técnico', 'Avanzado', 18, NULL, true, 3800.00),
('Flamenco', 'Arte español que combina baile, cante y guitarra', 'Intermedio', 12, NULL, true, 3300.00),
('Jazz', 'Danza moderna con influencias del jazz musical', 'Intermedio', 10, NULL, true, 3100.00);

-- 2. Insertar personas (profesores, estudiantes y administradores)
INSERT INTO persona (nombre, apellido, telefono, correo, tipo_persona, contraseña, activo, fecha_creacion, fecha_actualizacion) VALUES 
-- Administrador
('Admin', 'Sistema', '809-555-0000', 'admin@academia.com', 'administrador', '$2a$12$3NPl6vAvInuxUMOIYSCaCOmFBvTILuBgXVqjc9S/HAX.fQJ4Ozpam', true, NOW(), NOW()),

-- 3. Insertar profesores
INSERT INTO profesor (nombre, apellido, telefono, correo, especialidad, fecha_contrato, contraseña, activo, fecha_creacion, fecha_actualizacion, id_persona) VALUES 
('María', 'Zambrano', '809-555-0001', 'maria.zambrano@academia.com', 'Salsa y Bachata', '2023-01-15', '$2a$12$3NPl6vAvInuxUMOIYSCaCOmFBvTILuBgXVqjc9S/HAX.fQJ4Ozpam', true, NOW(), NOW(), 2),
('Carlos', 'Macías', '809-555-0002', 'carlos.macias@academia.com', 'Hip Hop y Reggaeton', '2023-02-01', '$2a$12$3NPl6vAvInuxUMOIYSCaCOmFBvTILuBgXVqjc9S/HAX.fQJ4Ozpam', true, NOW(), NOW(), 3),
('Ana', 'Cedeño', '809-555-0003', 'ana.cedeno@academia.com', 'Ballet Clásico', '2023-03-10', '$2a$12$3NPl6vAvInuxUMOIYSCaCOmFBvTILuBgXVqjc9S/HAX.fQJ4Ozpam', true, NOW(), NOW(), 4),
('Luis', 'Moreira', '809-555-0004', 'luis.moreira@academia.com', 'Tango y Flamenco', '2023-04-01', '$2a$12$3NPl6vAvInuxUMOIYSCaCOmFBvTILuBgXVqjc9S/HAX.fQJ4Ozpam', true, NOW(), NOW(), 5),
('Isabella', 'Vera', '809-555-0005', 'isabella.vera@academia.com', 'Kizomba y Jazz', '2023-05-15', '$2a$12$3NPl6vAvInuxUMOIYSCaCOmFBvTILuBgXVqjc9S/HAX.fQJ4Ozpam', true, NOW(), NOW(), 6);

-- 4. Insertar estudiantes
INSERT INTO estudiante (nombre, apellido, fecha_nacimiento_alu, genero, condiciones_med_alu, activo, fecha_creacion, fecha_actualizacion) VALUES 
('Juan', 'Zambrano', '1995-05-20', 'M', NULL, true, NOW(), NOW()),
('Sofía', 'Macías', '2000-08-15', 'F', 'Alergia a ciertos perfumes', true, NOW(), NOW()),
('Miguel', 'Cedeño', '1998-12-03', 'M', NULL, true, NOW(), NOW()),
('Carmen', 'Moreira', '2001-03-25', 'F', NULL, true, NOW(), NOW()),
('Roberto', 'Vera', '1997-09-10', 'M', 'Lesión previa en rodilla izquierda', true, NOW(), NOW()),
('Valentina', 'Pincay', '1999-07-12', 'F', NULL, true, NOW(), NOW()),
('Diego', 'Loor', '2002-01-08', 'M', NULL, true, NOW(), NOW()),
('Camila', 'Delgado', '1996-11-30', 'F', 'Diabetes tipo 1', true, NOW(), NOW()),
('Andrés', 'Mero', '2003-04-18', 'M', NULL, true, NOW(), NOW()),
('Lucía', 'Chávez', '1994-09-22', 'F', NULL, true, NOW(), NOW()),
('Gabriel', 'Intriago', '2001-06-14', 'M', 'Asma leve', true, NOW(), NOW()),
('Natalia', 'Arteaga', '1998-02-28', 'F', NULL, true, NOW(), NOW());

-- 5. Insertar clases
INSERT INTO clase (nombre_clase, dia_semana, hora, duracion_minutos, capacidad_max, precio_mensu_clas, activa, fecha_inicio, fecha_fin, id_profesor, id_estilo) VALUES 
-- Clases de María Zambrano (Salsa y Bachata)
('Salsa Principiantes', 'Lunes', '18:00', 60, 15, 2500.00, true, '2024-01-01', NULL, 1, 1),
('Bachata Intermedio', 'Miércoles', '19:00', 60, 12, 2800.00, true, '2024-01-01', NULL, 1, 2),
('Salsa Avanzada', 'Viernes', '20:00', 75, 10, 3200.00, true, '2024-01-01', NULL, 1, 1),
('Merengue Social', 'Sábado', '10:00', 60, 16, 2300.00, true, '2024-01-01', NULL, 1, 3),

-- Clases de Carlos Macías (Hip Hop y Reggaeton)
('Hip Hop Juvenil', 'Martes', '17:00', 90, 20, 3000.00, true, '2024-01-01', NULL, 2, 5),
('Reggaeton Fitness', 'Jueves', '18:30', 45, 18, 2200.00, true, '2024-01-01', NULL, 2, 4),
('Hip Hop Adultos', 'Sábado', '14:00', 60, 15, 2700.00, true, '2024-01-01', NULL, 2, 5),

-- Clases de Ana Cedeño (Ballet)
('Ballet Clásico Niños', 'Lunes', '16:00', 60, 12, 2800.00, true, '2024-01-01', NULL, 3, 6),
('Ballet Clásico Adultos', 'Viernes', '16:00', 75, 10, 3500.00, true, '2024-01-01', NULL, 3, 6),
('Ballet Intermedio', 'Miércoles', '17:00', 90, 8, 4000.00, true, '2024-01-01', NULL, 3, 6),

-- Clases de Luis Moreira (Tango y Flamenco)
('Tango Argentino', 'Martes', '20:00', 90, 14, 3800.00, true, '2024-01-01', NULL, 4, 8),
('Flamenco Básico', 'Jueves', '19:30', 75, 12, 3300.00, true, '2024-01-01', NULL, 4, 9),

-- Clases de Isabella Vera (Kizomba y Jazz)
('Kizomba Sensual', 'Miércoles', '21:00', 60, 16, 2900.00, true, '2024-01-01', NULL, 5, 7),
('Jazz Moderno', 'Sábado', '11:30', 75, 18, 3100.00, true, '2024-01-01', NULL, 5, 10);

-- 6. Insertar inscripciones
INSERT INTO inscripcion (fecha_insc, estado, id_alumno, id_clase) VALUES 
-- Inscripciones de Juan Pérez
('2024-01-15', 'Activa', 1, 1),  -- Salsa Principiantes
('2024-01-15', 'Activa', 1, 5),  -- Hip Hop Juvenil

-- Inscripciones de Sofía López
('2024-01-20', 'Activa', 2, 2),  -- Bachata Intermedio
('2024-01-20', 'Activa', 2, 9),  -- Ballet Clásico Adultos

-- Inscripciones de Miguel Hernández
('2024-02-01', 'Activa', 3, 1),  -- Salsa Principiantes
('2024-02-01', 'Activa', 3, 6),  -- Reggaeton Fitness

-- Inscripciones de Carmen Jiménez
('2024-02-10', 'Activa', 4, 4),  -- Merengue Social
('2024-02-10', 'Activa', 4, 13), -- Kizomba Sensual

-- Inscripciones de Roberto Morales
('2024-02-15', 'Activa', 5, 5),  -- Hip Hop Juvenil
('2024-02-15', 'Activa', 5, 7),  -- Hip Hop Adultos

-- Inscripciones de Valentina Castro
('2024-03-01', 'Activa', 6, 8),  -- Ballet Clásico Niños
('2024-03-01', 'Activa', 6, 14), -- Jazz Moderno

-- Inscripciones de Diego Ramírez
('2024-03-05', 'Activa', 7, 3),  -- Salsa Avanzada
('2024-03-05', 'Activa', 7, 11), -- Tango Argentino

-- Inscripciones de Camila Torres
('2024-03-10', 'Activa', 8, 10), -- Ballet Intermedio
('2024-03-10', 'Activa', 8, 12), -- Flamenco Básico

-- Inscripciones de Andrés Mendoza
('2024-03-15', 'Activa', 9, 6),  -- Reggaeton Fitness
('2024-03-15', 'Activa', 9, 7),  -- Hip Hop Adultos

-- Inscripciones de Lucía Guerrero
('2024-03-20', 'Activa', 10, 2), -- Bachata Intermedio
('2024-03-20', 'Activa', 10, 13),-- Kizomba Sensual

-- Inscripciones de Gabriel Silva
('2024-03-25', 'Activa', 11, 1), -- Salsa Principiantes
('2024-03-25', 'Activa', 11, 4), -- Merengue Social

-- Inscripciones de Natalia Rojas
('2024-04-01', 'Activa', 12, 9), -- Ballet Clásico Adultos
('2024-04-01', 'Activa', 12, 14);-- Jazz Moderno

-- 7. Insertar representantes (para estudiantes menores de edad)
INSERT INTO representante (nombre, apellido, telefono, correo, parentesco, activo, fecha_creacion, id_alumno) VALUES 
('Carlos', 'Pincay', '809-555-0201', 'carlos.pincay@email.com', 'Padre', true, NOW(), 6),  -- Padre de Valentina Pincay
('María', 'Loor', '809-555-0202', 'maria.loor@email.com', 'Madre', true, NOW(), 7), -- Madre de Diego Loor
('José', 'Mero', '809-555-0203', 'jose.mero@email.com', 'Padre', true, NOW(), 9);   -- Padre de Andrés Mero

-- 8. Insertar cobros
INSERT INTO cobro (monto, fecha_pago, metodo_pago, mes_correspondiente, estado_cobro, fecha_creacion, id_alumno) VALUES 
-- Enero 2024
(5500.00, '2024-01-15', 'Efectivo', 'Enero 2024', 'pagado', NOW(), 1),      -- Juan (2 clases)
(6300.00, '2024-01-20', 'Transferencia', 'Enero 2024', 'pagado', NOW(), 2), -- Sofía (2 clases)
(4700.00, '2024-02-01', 'Tarjeta', 'Febrero 2024', 'pagado', NOW(), 3),     -- Miguel (2 clases)

-- Febrero 2024
(5200.00, '2024-02-10', 'Efectivo', 'Febrero 2024', 'pagado', NOW(), 4),    -- Carmen (2 clases)
(5700.00, '2024-02-15', 'Transferencia', 'Febrero 2024', 'pagado', NOW(), 5), -- Roberto (2 clases)
(5900.00, '2024-03-01', 'Tarjeta', 'Marzo 2024', 'pagado', NOW(), 6),       -- Valentina (2 clases)

-- Marzo 2024
(7000.00, '2024-03-05', 'Efectivo', 'Marzo 2024', 'pagado', NOW(), 7),      -- Diego (2 clases)
(7300.00, '2024-03-10', 'Transferencia', 'Marzo 2024', 'pagado', NOW(), 8), -- Camila (2 clases)
(4900.00, '2024-03-15', 'Tarjeta', 'Marzo 2024', 'pagado', NOW(), 9),       -- Andrés (2 clases)

-- Abril 2024 - Pagos pendientes (sin fecha ni método de pago)
(5700.00, NULL, NULL, 'Abril 2024', 'pendiente', NOW(), 10), -- Lucía (2 clases)
(4800.00, NULL, NULL, 'Abril 2024', 'pendiente', NOW(), 11), -- Gabriel (2 clases)
(6600.00, NULL, NULL, 'Abril 2024', 'pendiente', NOW(), 12); -- Natalia (2 clases)

-- 9. Insertar asistencias (últimas 4 semanas)
INSERT INTO asistencia (fecha_asis, estado_asis, id_alumno, id_clase) VALUES 
-- Semana 1 (Marzo 2024)
('2024-03-04', 'presente', 1, 1),   -- Juan - Salsa Principiantes (Lunes)
('2024-03-05', 'presente', 1, 5),   -- Juan - Hip Hop Juvenil (Martes)
('2024-03-06', 'presente', 2, 2),   -- Sofía - Bachata Intermedio (Miércoles)
('2024-03-08', 'presente', 2, 9),   -- Sofía - Ballet Clásico Adultos (Viernes)
('2024-03-04', 'presente', 3, 1),   -- Miguel - Salsa Principiantes (Lunes)
('2024-03-07', 'ausente', 3, 6),    -- Miguel - Reggaeton Fitness (Jueves)

-- Semana 2
('2024-03-11', 'presente', 1, 1),   -- Juan - Salsa Principiantes
('2024-03-12', 'tarde', 1, 5),      -- Juan - Hip Hop Juvenil
('2024-03-13', 'presente', 2, 2),   -- Sofía - Bachata Intermedio
('2024-03-15', 'presente', 2, 9),   -- Sofía - Ballet Clásico Adultos
('2024-03-11', 'ausente', 3, 1),    -- Miguel - Salsa Principiantes
('2024-03-14', 'presente', 3, 6),   -- Miguel - Reggaeton Fitness

-- Semana 3
('2024-03-18', 'presente', 4, 4),   -- Carmen - Merengue Social (Sábado)
('2024-03-20', 'presente', 4, 13),  -- Carmen - Kizomba Sensual (Miércoles)
('2024-03-19', 'presente', 5, 5),   -- Roberto - Hip Hop Juvenil (Martes)
('2024-03-23', 'presente', 5, 7),   -- Roberto - Hip Hop Adultos (Sábado)
('2024-03-18', 'presente', 6, 8),   -- Valentina - Ballet Clásico Niños (Lunes)
('2024-03-23', 'tarde', 6, 14),     -- Valentina - Jazz Moderno (Sábado)

-- Semana 4 (más reciente)
('2024-03-25', 'presente', 7, 3),   -- Diego - Salsa Avanzada (Viernes)
('2024-03-26', 'presente', 7, 11),  -- Diego - Tango Argentino (Martes)
('2024-03-27', 'presente', 8, 10),  -- Camila - Ballet Intermedio (Miércoles)
('2024-03-28', 'ausente', 8, 12),   -- Camila - Flamenco Básico (Jueves)
('2024-03-28', 'presente', 9, 6),   -- Andrés - Reggaeton Fitness (Jueves)
('2024-03-30', 'presente', 9, 7),   -- Andrés - Hip Hop Adultos (Sábado)

-- Asistencias adicionales para completar el historial
('2024-04-01', 'presente', 10, 2),  -- Lucía - Bachata Intermedio
('2024-04-03', 'presente', 10, 13), -- Lucía - Kizomba Sensual
('2024-04-01', 'presente', 11, 1),  -- Gabriel - Salsa Principiantes
('2024-04-06', 'tarde', 11, 4),     -- Gabriel - Merengue Social
('2024-04-05', 'presente', 12, 9),  -- Natalia - Ballet Clásico Adultos
('2024-04-06', 'presente', 12, 14); -- Natalia - Jazz Moderno