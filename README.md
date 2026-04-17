[bd.txt](https://github.com/user-attachments/files/26807323/bd.txt)
-- =========================================
-- БД: Учет заявок на поступление
-- PostgreSQL
-- =========================================

DROP TABLE IF EXISTS application_documents CASCADE;
DROP TABLE IF EXISTS application_results CASCADE;
DROP TABLE IF EXISTS application_directions CASCADE;
DROP TABLE IF EXISTS applications CASCADE;
DROP TABLE IF EXISTS applicants CASCADE;
DROP TABLE IF EXISTS commission_staff CASCADE;
DROP TABLE IF EXISTS directions CASCADE;
DROP TABLE IF EXISTS education_levels CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- =========================================
-- 1. Пользователи
-- =========================================
CREATE TABLE users (
    id              BIGSERIAL PRIMARY KEY,
    email           VARCHAR(255) NOT NULL UNIQUE,
    password_hash   VARCHAR(255) NOT NULL,
    role            VARCHAR(20) NOT NULL CHECK (role IN ('APPLICANT', 'COMMISSION')),
    created_at      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =========================================
-- 2. Уровни образования
-- =========================================
CREATE TABLE education_levels (
    id              BIGSERIAL PRIMARY KEY,
    name            VARCHAR(50) NOT NULL UNIQUE
);

-- =========================================
-- 3. Направления подготовки
-- =========================================
CREATE TABLE directions (
    id                  BIGSERIAL PRIMARY KEY,
    code                VARCHAR(20) NOT NULL UNIQUE,
    name                VARCHAR(255) NOT NULL,
    profile             VARCHAR(255),
    education_level_id  BIGINT NOT NULL REFERENCES education_levels(id) ON DELETE RESTRICT
);

-- =========================================
-- 4. Абитуриенты
-- =========================================
CREATE TABLE applicants (
    id                          BIGSERIAL PRIMARY KEY,
    user_id                     BIGINT NOT NULL UNIQUE REFERENCES users(id) ON DELETE CASCADE,
    full_name                   VARCHAR(255) NOT NULL,
    passport_data               VARCHAR(100) NOT NULL,
    snils                       VARCHAR(20) NOT NULL UNIQUE,
    phone                       VARCHAR(20) NOT NULL,
    parent_full_name            VARCHAR(255) NOT NULL,
    previous_education_place    VARCHAR(255) NOT NULL
);

-- =========================================
-- 5. Сотрудники приемной комиссии
-- =========================================
CREATE TABLE commission_staff (
    id              BIGSERIAL PRIMARY KEY,
    user_id         BIGINT NOT NULL UNIQUE REFERENCES users(id) ON DELETE CASCADE,
    full_name       VARCHAR(255) NOT NULL,
    position_name   VARCHAR(100) NOT NULL
);

-- =========================================
-- 6. Заявления
-- =========================================
CREATE TABLE applications (
    id                      BIGSERIAL PRIMARY KEY,
    application_number      VARCHAR(30) NOT NULL UNIQUE,
    applicant_id            BIGINT NOT NULL REFERENCES applicants(id) ON DELETE CASCADE,
    education_level_id      BIGINT NOT NULL REFERENCES education_levels(id) ON DELETE RESTRICT,
    status                  VARCHAR(20) NOT NULL CHECK (status IN ('ПОДАНО', 'ГОТОВО', 'В_ДОРАБОТКУ')),
    comment_text            TEXT,
    assigned_staff_id       BIGINT REFERENCES commission_staff(id) ON DELETE SET NULL,
    submitted_at            TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at              TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =========================================
-- 7. Выбранные направления в заявлении
-- =========================================
CREATE TABLE application_directions (
    id              BIGSERIAL PRIMARY KEY,
    application_id  BIGINT NOT NULL REFERENCES applications(id) ON DELETE CASCADE,
    direction_id    BIGINT NOT NULL REFERENCES directions(id) ON DELETE RESTRICT,
    priority_no     INT NOT NULL CHECK (priority_no BETWEEN 1 AND 5),
    CONSTRAINT uq_application_direction UNIQUE (application_id, direction_id),
    CONSTRAINT uq_application_priority UNIQUE (application_id, priority_no)
);

-- =========================================
-- 8. Результаты / баллы
-- score_type:
--   EGE       -> для бакалавриата/специалитета
--   ATTESTAT  -> для СПО
--   DIPLOMA   -> для магистратуры
-- =========================================
CREATE TABLE application_results (
    id              BIGSERIAL PRIMARY KEY,
    application_id  BIGINT NOT NULL REFERENCES applications(id) ON DELETE CASCADE,
    score_type      VARCHAR(20) NOT NULL CHECK (score_type IN ('EGE', 'ATTESTAT', 'DIPLOMA')),
    subject_name    VARCHAR(100),
    score_value     NUMERIC(5,2) NOT NULL,
    CONSTRAINT chk_positive_score CHECK (score_value >= 0)
);

-- =========================================
-- 9. Документы
-- =========================================
CREATE TABLE application_documents (
    id                  BIGSERIAL PRIMARY KEY,
    application_id      BIGINT NOT NULL REFERENCES applications(id) ON DELETE CASCADE,
    document_type       VARCHAR(50) NOT NULL CHECK (document_type IN ('DOCUMENT_EDUCATION')),
    file_name           VARCHAR(255) NOT NULL,
    file_path           VARCHAR(500) NOT NULL,
    uploaded_at         TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_pdf_file CHECK (LOWER(file_name) LIKE '%.pdf')
);

-- =========================================
-- Триггер: обновление updated_at
-- =========================================
CREATE OR REPLACE FUNCTION set_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at := CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_applications_updated_at
BEFORE UPDATE ON applications
FOR EACH ROW
EXECUTE FUNCTION set_updated_at();

-- =========================================
-- Триггер: проверка соответствия направления уровню образования
-- =========================================
CREATE OR REPLACE FUNCTION check_direction_matches_application_level()
RETURNS TRIGGER AS $$
DECLARE
    app_level_id BIGINT;
    dir_level_id BIGINT;
BEGIN
    SELECT education_level_id
    INTO app_level_id
    FROM applications
    WHERE id = NEW.application_id;

    SELECT education_level_id
    INTO dir_level_id
    FROM directions
    WHERE id = NEW.direction_id;

    IF app_level_id IS NULL OR dir_level_id IS NULL THEN
        RAISE EXCEPTION 'Заявление или направление не найдено';
    END IF;

    IF app_level_id <> dir_level_id THEN
        RAISE EXCEPTION 'Направление не соответствует выбранному уровню образования';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_check_direction_matches_application_level
BEFORE INSERT OR UPDATE ON application_directions
FOR EACH ROW
EXECUTE FUNCTION check_direction_matches_application_level();

-- =========================================
-- Триггер: не более 5 направлений в одном заявлении
-- =========================================
CREATE OR REPLACE FUNCTION check_max_5_directions()
RETURNS TRIGGER AS $$
DECLARE
    dir_count INT;
BEGIN
    SELECT COUNT(*)
    INTO dir_count
    FROM application_directions
    WHERE application_id = NEW.application_id;

    IF TG_OP = 'INSERT' AND dir_count >= 5 THEN
        RAISE EXCEPTION 'Нельзя выбрать более 5 направлений для одного заявления';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_check_max_5_directions
BEFORE INSERT ON application_directions
FOR EACH ROW
EXECUTE FUNCTION check_max_5_directions();

-- =========================================
-- Триггер: проверка типа и диапазона результатов
-- =========================================
CREATE OR REPLACE FUNCTION check_result_by_education_level()
RETURNS TRIGGER AS $$
DECLARE
    level_name VARCHAR(50);
BEGIN
    SELECT el.name
    INTO level_name
    FROM applications a
    JOIN education_levels el ON el.id = a.education_level_id
    WHERE a.id = NEW.application_id;

    IF level_name IS NULL THEN
        RAISE EXCEPTION 'Не найден уровень образования для заявления';
    END IF;

    IF level_name = 'СПО' THEN
        IF NEW.score_type <> 'ATTESTAT' THEN
            RAISE EXCEPTION 'Для СПО должен указываться только средний балл аттестата';
        END IF;
        IF NEW.score_value > 5 THEN
            RAISE EXCEPTION 'Средний балл аттестата не может быть больше 5';
        END IF;
        IF NEW.subject_name IS NOT NULL THEN
            RAISE EXCEPTION 'Для среднего балла аттестата предмет не указывается';
        END IF;

    ELSIF level_name IN ('Бакалавриат', 'Специалитет') THEN
        IF NEW.score_type <> 'EGE' THEN
            RAISE EXCEPTION 'Для бакалавриата и специалитета указываются только баллы ЕГЭ';
        END IF;
        IF NEW.score_value > 100 THEN
            RAISE EXCEPTION 'Баллы ЕГЭ не могут быть больше 100';
        END IF;
        IF NEW.subject_name IS NULL OR LENGTH(TRIM(NEW.subject_name)) = 0 THEN
            RAISE EXCEPTION 'Для ЕГЭ нужно указать предмет';
        END IF;

    ELSIF level_name = 'Магистратура' THEN
        IF NEW.score_type <> 'DIPLOMA' THEN
            RAISE EXCEPTION 'Для магистратуры должен указываться только средний балл диплома';
        END IF;
        IF NEW.score_value > 100 THEN
            RAISE EXCEPTION 'Средний балл диплома не может быть больше 100';
        END IF;
        IF NEW.subject_name IS NOT NULL THEN
            RAISE EXCEPTION 'Для среднего балла диплома предмет не указывается';
        END IF;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_check_result_by_education_level
BEFORE INSERT OR UPDATE ON application_results
FOR EACH ROW
EXECUTE FUNCTION check_result_by_education_level();

-- =========================================
-- ДАННЫЕ
-- =========================================

-- 1. Уровни образования
INSERT INTO education_levels (name) VALUES
('СПО'),
('Бакалавриат'),
('Специалитет'),
('Магистратура');

-- 2. Направления подготовки
-- СПО
INSERT INTO directions (code, name, profile, education_level_id)
SELECT '11.01.01', 'Монтажник радиоэлектронной аппаратуры и приборов', NULL, id
FROM education_levels WHERE name = 'СПО';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '08.02.01', 'Строительство и эксплуатация зданий и сооружений', NULL, id
FROM education_levels WHERE name = 'СПО';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '08.02.05', 'Строительство и эксплуатация автомобильных дорог и аэродромов', NULL, id
FROM education_levels WHERE name = 'СПО';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '08.02.08', 'Монтаж и эксплуатация оборудования и систем газоснабжения', NULL, id
FROM education_levels WHERE name = 'СПО';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '08.02.13', 'Монтаж и эксплуатация внутренних сантехнических устройств, кондиционирования воздуха и вентиляции', NULL, id
FROM education_levels WHERE name = 'СПО';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '09.02.01', 'Компьютерные системы и комплексы', NULL, id
FROM education_levels WHERE name = 'СПО';

-- Бакалавриат
INSERT INTO directions (code, name, profile, education_level_id)
SELECT '07.03.01', 'Архитектура', 'Архитектура', id
FROM education_levels WHERE name = 'Бакалавриат';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '07.03.02', 'Реконструкция и реставрация архитектурного наследия', 'Реконструкция и реставрация архитектурного наследия', id
FROM education_levels WHERE name = 'Бакалавриат';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '07.03.03', 'Дизайн архитектурной среды', 'Дизайн архитектурной среды', id
FROM education_levels WHERE name = 'Бакалавриат';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '07.03.04', 'Градостроительство', 'Градостроительное проектирование', id
FROM education_levels WHERE name = 'Бакалавриат';

-- Специалитет
INSERT INTO directions (code, name, profile, education_level_id)
SELECT '10.05.02', 'Информационная безопасность телекоммуникационных систем', NULL, id
FROM education_levels WHERE name = 'Специалитет';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '11.05.01', 'Радиоэлектронные системы и комплексы', NULL, id
FROM education_levels WHERE name = 'Специалитет';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '24.05.02', 'Проектирование авиационных и ракетных двигателей', NULL, id
FROM education_levels WHERE name = 'Специалитет';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '24.05.07', 'Самолето- и вертолетостроение', NULL, id
FROM education_levels WHERE name = 'Специалитет';

-- Магистратура
INSERT INTO directions (code, name, profile, education_level_id)
SELECT '07.04.01', 'Архитектура', 'Актуальные направления теории и практики архитектуры', id
FROM education_levels WHERE name = 'Магистратура';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '07.04.02', 'Реконструкция и реставрация архитектурного наследия', 'Реконструкция и реставрация архитектурного наследия', id
FROM education_levels WHERE name = 'Магистратура';

INSERT INTO directions (code, name, profile, education_level_id)
SELECT '07.04.03', 'Дизайн архитектурной среды', 'Дизайн архитектурной среды', id
FROM education_levels WHERE name = 'Магистратура';

-- 3. Пользователи
INSERT INTO users (email, password_hash, role) VALUES
('ivan.petrov@mail.ru', 'hash_ivan_123', 'APPLICANT'),
('anna.smirnova@mail.ru', 'hash_anna_123', 'APPLICANT'),
('egor.volkov@mail.ru', 'hash_egor_123', 'APPLICANT'),
('maria.orlova@mail.ru', 'hash_maria_123', 'APPLICANT'),
('nikita.sokolov@mail.ru', 'hash_nikita_123', 'APPLICANT'),
('daria.kozlova@mail.ru', 'hash_daria_123', 'APPLICANT'),
('pavel.morozov@mail.ru', 'hash_pavel_123', 'APPLICANT'),
('olga.ivanova@mail.ru', 'hash_olga_123', 'APPLICANT'),
('commission1@vstu.ru', 'hash_comm_1', 'COMMISSION'),
('commission2@vstu.ru', 'hash_comm_2', 'COMMISSION');

-- 4. Абитуриенты
INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Петров Иван Сергеевич', '4510 123456, выдан ОВД Центрального района г. Воронежа', '123-456-789 01', '+7-910-111-22-33', 'Петров Сергей Александрович', 'МБОУ СОШ №12 г. Воронеж'
FROM users WHERE email = 'ivan.petrov@mail.ru';

INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Смирнова Анна Дмитриевна', '4511 654321, выдан ОВД Коминтерновского района г. Воронежа', '123-456-789 02', '+7-910-222-33-44', 'Смирнова Елена Викторовна', 'МБОУ Лицей №8 г. Воронеж'
FROM users WHERE email = 'anna.smirnova@mail.ru';

INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Волков Егор Павлович', '4512 112233, выдан ОВД Ленинского района г. Воронежа', '123-456-789 03', '+7-910-333-44-55', 'Волкова Наталья Андреевна', 'ГБПОУ ВО Воронежский строительный техникум'
FROM users WHERE email = 'egor.volkov@mail.ru';

INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Орлова Мария Алексеевна', '4513 445566, выдан ОВД Советского района г. Воронежа', '123-456-789 04', '+7-910-444-55-66', 'Орлова Ирина Николаевна', 'МБОУ Гимназия №2 г. Воронеж'
FROM users WHERE email = 'maria.orlova@mail.ru';

INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Соколов Никита Романович', '4514 778899, выдан ОВД Левобережного района г. Воронежа', '123-456-789 05', '+7-910-555-66-77', 'Соколова Ольга Владимировна', 'МБОУ СОШ №37 г. Воронеж'
FROM users WHERE email = 'nikita.sokolov@mail.ru';

INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Козлова Дарья Игоревна', '4515 998877, выдан ОВД Железнодорожного района г. Воронежа', '123-456-789 06', '+7-910-666-77-88', 'Козлова Светлана Петровна', 'ФГБОУ ВО Воронежский государственный технический университет'
FROM users WHERE email = 'daria.kozlova@mail.ru';

INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Морозов Павел Андреевич', '4516 556677, выдан ОВД Центрального района г. Воронежа', '123-456-789 07', '+7-910-777-88-99', 'Морозова Татьяна Сергеевна', 'МБОУ СОШ №45 г. Воронеж'
FROM users WHERE email = 'pavel.morozov@mail.ru';

INSERT INTO applicants (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
SELECT id, 'Иванова Ольга Максимовна', '4517 334455, выдан ОВД Коминтерновского района г. Воронежа', '123-456-789 08', '+7-910-888-99-00', 'Иванова Марина Олеговна', 'Воронежский колледж строительных технологий'
FROM users WHERE email = 'olga.ivanova@mail.ru';

-- 5. Сотрудники приемной комиссии
INSERT INTO commission_staff (user_id, full_name, position_name)
SELECT id, 'Кузнецова Наталья Викторовна', 'Специалист приемной комиссии'
FROM users WHERE email = 'commission1@vstu.ru';

INSERT INTO commission_staff (user_id, full_name, position_name)
SELECT id, 'Громов Алексей Ильич', 'Ответственный секретарь'
FROM users WHERE email = 'commission2@vstu.ru';

-- 6. Заявления
INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0001',
    a.id,
    el.id,
    'ПОДАНО',
    NULL,
    cs.id,
    '2025-06-20 10:15:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'Бакалавриат'
JOIN commission_staff cs ON cs.full_name = 'Кузнецова Наталья Викторовна'
WHERE u.email = 'ivan.petrov@mail.ru';

INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0002',
    a.id,
    el.id,
    'ГОТОВО',
    'Документы проверены, заявление принято к дальнейшему рассмотрению',
    cs.id,
    '2025-06-21 11:30:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'СПО'
JOIN commission_staff cs ON cs.full_name = 'Громов Алексей Ильич'
WHERE u.email = 'anna.smirnova@mail.ru';

INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0003',
    a.id,
    el.id,
    'В_ДОРАБОТКУ',
    'Необходимо загрузить более читаемую копию документа об образовании',
    cs.id,
    '2025-06-21 14:20:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'Магистратура'
JOIN commission_staff cs ON cs.full_name = 'Кузнецова Наталья Викторовна'
WHERE u.email = 'egor.volkov@mail.ru';

INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0004',
    a.id,
    el.id,
    'ГОТОВО',
    'Анкета и результаты ЕГЭ заполнены корректно',
    cs.id,
    '2025-06-22 09:10:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'Бакалавриат'
JOIN commission_staff cs ON cs.full_name = 'Громов Алексей Ильич'
WHERE u.email = 'maria.orlova@mail.ru';

INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0005',
    a.id,
    el.id,
    'ПОДАНО',
    NULL,
    cs.id,
    '2025-06-22 12:45:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'Специалитет'
JOIN commission_staff cs ON cs.full_name = 'Кузнецова Наталья Викторовна'
WHERE u.email = 'nikita.sokolov@mail.ru';

INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0006',
    a.id,
    el.id,
    'ГОТОВО',
    'Документы соответствуют требованиям приемной кампании',
    cs.id,
    '2025-06-23 08:50:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'Магистратура'
JOIN commission_staff cs ON cs.full_name = 'Громов Алексей Ильич'
WHERE u.email = 'daria.kozlova@mail.ru';

INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0007',
    a.id,
    el.id,
    'В_ДОРАБОТКУ',
    'Проверьте корректность указания паспортных данных',
    cs.id,
    '2025-06-23 13:25:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'СПО'
JOIN commission_staff cs ON cs.full_name = 'Кузнецова Наталья Викторовна'
WHERE u.email = 'pavel.morozov@mail.ru';

INSERT INTO applications (application_number, applicant_id, education_level_id, status, comment_text, assigned_staff_id, submitted_at)
SELECT
    'APP-2025-0008',
    a.id,
    el.id,
    'ПОДАНО',
    NULL,
    cs.id,
    '2025-06-24 15:40:00'
FROM applicants a
JOIN users u ON u.id = a.user_id
JOIN education_levels el ON el.name = 'Специалитет'
JOIN commission_staff cs ON cs.full_name = 'Громов Алексей Ильич'
WHERE u.email = 'olga.ivanova@mail.ru';

-- 7. Направления в заявлениях

-- APP-2025-0001 Бакалавриат
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0001' AND d.code = '07.03.01';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0001' AND d.code = '07.03.03';

-- APP-2025-0002 СПО
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0002' AND d.code = '09.02.01';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0002' AND d.code = '11.01.01';

-- APP-2025-0003 Магистратура
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0003' AND d.code = '07.04.01';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0003' AND d.code = '07.04.02';

-- APP-2025-0004 Бакалавриат
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0004' AND d.code = '07.03.04';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0004' AND d.code = '07.03.02';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 3
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0004' AND d.code = '07.03.01';

-- APP-2025-0005 Специалитет
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0005' AND d.code = '10.05.02';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0005' AND d.code = '11.05.01';

-- APP-2025-0006 Магистратура
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0006' AND d.code = '07.04.03';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0006' AND d.code = '07.04.01';

-- APP-2025-0007 СПО
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0007' AND d.code = '08.02.01';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0007' AND d.code = '08.02.05';

-- APP-2025-0008 Специалитет
INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 1
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0008' AND d.code = '24.05.07';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 2
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0008' AND d.code = '24.05.02';

INSERT INTO application_directions (application_id, direction_id, priority_no)
SELECT a.id, d.id, 3
FROM applications a, directions d
WHERE a.application_number = 'APP-2025-0008' AND d.code = '11.05.01';

-- 8. Результаты

-- APP-2025-0001 Бакалавриат -> ЕГЭ
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Русский язык', 84 FROM applications WHERE application_number = 'APP-2025-0001';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Математика', 78 FROM applications WHERE application_number = 'APP-2025-0001';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Обществознание', 81 FROM applications WHERE application_number = 'APP-2025-0001';

-- APP-2025-0002 СПО -> аттестат
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'ATTESTAT', NULL, 4.70 FROM applications WHERE application_number = 'APP-2025-0002';

-- APP-2025-0003 Магистратура -> диплом
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'DIPLOMA', NULL, 88.50 FROM applications WHERE application_number = 'APP-2025-0003';

-- APP-2025-0004 Бакалавриат -> ЕГЭ
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Русский язык', 91 FROM applications WHERE application_number = 'APP-2025-0004';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Математика', 86 FROM applications WHERE application_number = 'APP-2025-0004';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'История', 79 FROM applications WHERE application_number = 'APP-2025-0004';

-- APP-2025-0005 Специалитет -> ЕГЭ
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Русский язык', 76 FROM applications WHERE application_number = 'APP-2025-0005';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Математика', 82 FROM applications WHERE application_number = 'APP-2025-0005';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Информатика', 80 FROM applications WHERE application_number = 'APP-2025-0005';

-- APP-2025-0006 Магистратура -> диплом
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'DIPLOMA', NULL, 94.20 FROM applications WHERE application_number = 'APP-2025-0006';

-- APP-2025-0007 СПО -> аттестат
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'ATTESTAT', NULL, 4.30 FROM applications WHERE application_number = 'APP-2025-0007';

-- APP-2025-0008 Специалитет -> ЕГЭ
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Русский язык', 72 FROM applications WHERE application_number = 'APP-2025-0008';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Математика', 74 FROM applications WHERE application_number = 'APP-2025-0008';
INSERT INTO application_results (application_id, score_type, subject_name, score_value)
SELECT id, 'EGE', 'Физика', 77 FROM applications WHERE application_number = 'APP-2025-0008';

-- 9. Документы
INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'attestat_petrov.pdf', '/docs/attestat_petrov.pdf'
FROM applications WHERE application_number = 'APP-2025-0001';

INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'attestat_smirnova.pdf', '/docs/attestat_smirnova.pdf'
FROM applications WHERE application_number = 'APP-2025-0002';

INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'diploma_volkov.pdf', '/docs/diploma_volkov.pdf'
FROM applications WHERE application_number = 'APP-2025-0003';

INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'attestat_orlova.pdf', '/docs/attestat_orlova.pdf'
FROM applications WHERE application_number = 'APP-2025-0004';

INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'attestat_sokolov.pdf', '/docs/attestat_sokolov.pdf'
FROM applications WHERE application_number = 'APP-2025-0005';

INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'diploma_kozlova.pdf', '/docs/diploma_kozlova.pdf'
FROM applications WHERE application_number = 'APP-2025-0006';

INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'attestat_morozov.pdf', '/docs/attestat_morozov.pdf'
FROM applications WHERE application_number = 'APP-2025-0007';

INSERT INTO application_documents (application_id, document_type, file_name, file_path)
SELECT id, 'DOCUMENT_EDUCATION', 'attestat_ivanova.pdf', '/docs/attestat_ivanova.pdf'
FROM applications WHERE application_number = 'APP-2025-0008';
