-- This file was written with the assistance of an AI model.

use contacts;

set xact_abort on;

begin transaction;

delete from dbo.person;
delete from dbo.country;

declare @country_json nvarchar(max) = (
    select bulkcolumn
    from openrowset(bulk 'D:\Personal\Hobbies\Code\Projects\Source\Contacts\Contacts.WebApp\MockData\country.json', single_clob) as j
);

insert into dbo.country (
    Id,
    [Name],
    PhoneCode
)
select
    Id,
    [Name],
    PhoneCode
from openjson(@country_json)
with (
    Id uniqueidentifier '$.Id',
    [Name] nvarchar(100) '$.Name',
    PhoneCode nvarchar(5) '$.PhoneCode'
);

declare @person_json nvarchar(max) = (
    select bulkcolumn
    from openrowset(bulk 'D:\Personal\Hobbies\Code\Projects\Source\Contacts\Contacts.WebApp\MockData\person.json', single_clob) as j
);

insert into dbo.person (
    Id,
    [Name],
    Surname,
    Gender,
    BirthDate,
    EmailAddress,
    PhoneNumber,
    HomeAddress,
    CountryId,
    Note
)
select
    Id,
    [Name],
    Surname,
    Gender,
    BirthDate,
    EmailAddress,
    PhoneNumber,
    HomeAddress,
    CountryId,
    Note
from openjson(@person_json)
with (
    Id uniqueidentifier '$.Id',
    [Name] nvarchar(100) '$.Name',
    Surname nvarchar(100) '$.Surname',
    Gender nvarchar(20) '$.Gender',
    BirthDate date '$.BirthDate',
    EmailAddress nvarchar(254) '$.EmailAddress',
    PhoneNumber nvarchar(20) '$.PhoneNumber',
    HomeAddress nvarchar(200) '$.HomeAddress',
    CountryId uniqueidentifier '$.CountryId',
    Note nvarchar(500) '$.Note'
);

commit transaction;
