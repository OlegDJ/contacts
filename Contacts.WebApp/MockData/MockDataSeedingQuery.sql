USE contacts;

-- Initial iteration assisted by Google Gemini.

BEGIN TRANSACTION;

DECLARE @CountryJson NVARCHAR(MAX) = (
    SELECT BulkColumn
    FROM OPENROWSET(BULK 'D:\Personal\Hobbies\Code\Projects\Source\Contacts\Contacts.WebApp\MockData\country.json', SINGLE_CLOB) AS j
);

INSERT INTO dbo.country (Id, Name, PhoneCode)
SELECT
    CAST(Id AS UNIQUEIDENTIFIER),
    Name,
    PhoneCode
FROM OPENJSON(@CountryJson)
WITH (
    Id        NVARCHAR(36)  '$.Id',
    Name      NVARCHAR(100) '$.Name',
    PhoneCode NVARCHAR(16)  '$.PhoneCode'
);

DECLARE @PersonJson NVARCHAR(MAX) = (
    SELECT BulkColumn
    FROM OPENROWSET(BULK 'D:\Personal\Hobbies\Code\Projects\Source\Contacts\Contacts.WebApp\MockData\person.json', SINGLE_CLOB) AS j
);

INSERT INTO dbo.person (
    Id, Name, Surname, Gender, BirthDate,
    EmailAddress, PhoneNumber, HomeAddress, CountryId, Note
)
SELECT
    CAST(Id AS UNIQUEIDENTIFIER),
    Name,
    Surname,
    Gender,
    CAST(BirthDate AS DATE),
    EmailAddress,
    PhoneNumber,
    HomeAddress,
    CAST(CountryId AS UNIQUEIDENTIFIER),
    Note
FROM OPENJSON(@PersonJson)
WITH (
    Id           NVARCHAR(36)   '$.Id',
    Name         NVARCHAR(100)  '$.Name',
    Surname      NVARCHAR(100)  '$.Surname',
    Gender       NVARCHAR(32)   '$.Gender',
    BirthDate    VARCHAR(10)    '$.BirthDate',
    EmailAddress NVARCHAR(255)  '$.EmailAddress',
    PhoneNumber  NVARCHAR(32)   '$.PhoneNumber',
    HomeAddress  NVARCHAR(255)  '$.HomeAddress',
    CountryId    NVARCHAR(36)   '$.CountryId',
    Note         NVARCHAR(MAX)  '$.Note'
);

COMMIT TRANSACTION;
