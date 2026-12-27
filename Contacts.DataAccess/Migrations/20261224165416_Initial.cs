using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Contacts.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261224165416_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "country",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                PhoneCode = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_country", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "person",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Surname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                BirthDate = table.Column<DateOnly>(type: "date", nullable: true),
                EmailAddress = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                HomeAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_person", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "country",
            columns: new[] { "Id", "Name", "PhoneCode" },
            values: new object[,]
            {
                { new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "Japan", "+81" },
                { new Guid("4ee23b35-1855-454d-a648-80161104238b"), "Finland", null },
                { new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "Germany", "+49" },
                { new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "Ireland", "+353" },
                { new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), "USA", "+1" },
                { new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "Ukraine", "+380" },
                { new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "India", "+91" },
                { new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "Poland", "+48" }
            });

        migrationBuilder.InsertData(
            table: "person",
            columns: new[] { "Id", "BirthDate", "CountryId", "EmailAddress", "Gender", "HomeAddress", "Name", "Note", "PhoneNumber", "Surname" },
            values: new object[,]
            {
                { new Guid("004d0df8-2cd4-47a9-9d16-da1dac06122f"), new DateOnly(2002, 12, 21), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "galbasiniu@utexas.edu", "Male", "24932 Cottonwood Terrace", "Gannon", "In hac habitasse platea dictumst.", null, "Albasini" },
                { new Guid("0280c9ac-b9e2-4450-9aa5-7a231360bccb"), null, new Guid("4ee23b35-1855-454d-a648-80161104238b"), "acardoo1t@printfriendly.com", "Male", null, "Antonius", "Aenean lectus. Pellentesque eget nunc. Donec quis orci eget orci vehicula condimentum.", "4832785693", "Cardoo" },
                { new Guid("0392e698-8a07-468f-ad84-128beb36d3d7"), new DateOnly(1995, 6, 27), new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), null, null, "2964 Farwell Pass", "Fitz", "Praesent id massa id nisl venenatis lacinia. Aenean sit amet justo.", "6184849686", null },
                { new Guid("05efccc8-f75c-4c55-b0b1-fb44396c50aa"), new DateOnly(1997, 12, 12), new Guid("4ee23b35-1855-454d-a648-80161104238b"), null, null, "581 Lawn Terrace", "Cory", null, "6524406941", "Alders" },
                { new Guid("092ea559-17fb-4ebb-8cf3-5e32667bb7bf"), new DateOnly(1999, 3, 22), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "ganeleyb@newsvine.com", "Female", "8275 Golf Course Way", "Gillian", "Sed vel enim sit amet nunc viverra dapibus.", "3252134023", "Aneley" },
                { new Guid("0e5f55fb-8f9b-403d-b341-9b57cf90963b"), new DateOnly(2000, 4, 2), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "wcotsford2m@tripod.com", "Male", "8 Brown Trail", "Wyn", "Maecenas rhoncus aliquam lacus.", null, "Cotsford" },
                { new Guid("0eef6252-0064-4e95-a770-eb6a235b5648"), new DateOnly(1996, 12, 13), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "rgait5@cornell.edu", "Male", "323 Graceland Center", "Rahel", "In est risus, auctor sed, tristique in, tempus sit amet, sem. Fusce consequat.", "7391413981", "Gait" },
                { new Guid("15dec8fe-8235-43fe-b82a-28b6e4ac4bbc"), new DateOnly(1996, 8, 20), new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), "psmittona@foxnews.com", null, "87 Annamark Junction", "Pace", "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Proin interdum mauris non ligula pellentesque ultrices.", "5413992685", "Smitton" },
                { new Guid("1b33a663-2e2e-4b50-a720-b154256b04f0"), new DateOnly(2001, 3, 21), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "slarsend@yelp.com", "Female", "03221 Hintze Crossing", "Sela", "Cras pellentesque volutpat dui. Maecenas tristique, est et tempus semper, est quam pharetra magna, ac consequat metus sapien ut nunc.", "6783473059", "Larsen" },
                { new Guid("217fccd3-2171-4bb1-80eb-a8dfcc1b3256"), new DateOnly(1999, 11, 1), new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "ddimond2a@cdbaby.com", "Male", "3 Emmet Point", "Delly", "Pellentesque viverra pede ac diam. Cras pellentesque volutpat dui. Maecenas tristique, est et tempus semper, est quam pharetra magna, ac consequat metus sapien ut nunc.", "1466409407", "Dimond" },
                { new Guid("23708a49-139c-4f73-b096-c120a4221838"), new DateOnly(1997, 3, 7), null, "gmarcq1x@acquirethisname.com", "NonBinary", "704 Manley Place", "Gabriell", "Curabitur convallis.", "1748209903", "Marcq" },
                { new Guid("25898caf-64e0-4868-8ad9-9d4e2f86c631"), null, new Guid("4ee23b35-1855-454d-a648-80161104238b"), "nfawlkes2p@vk.com", "Other", "21 Basil Crossing", "Nollie", "Integer non velit.", "4977428243", "Fawlkes" },
                { new Guid("26a5a3d2-3b98-42ec-9ff7-8574b406b6bd"), new DateOnly(2002, 4, 11), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "ematteauj@storify.com", "Other", "8 Judy Avenue", "Elsworth", null, "5967401850", "Matteau" },
                { new Guid("27265879-b321-4f11-9eda-255028d258bc"), new DateOnly(2000, 10, 13), new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), "alingef@illinois.edu", "Other", "67390 Memorial Drive", "Adelaida", "Pellentesque ultrices mattis odio. Donec vitae nisi. Nam ultrices, libero non mattis pulvinar, nulla pede ullamcorper augue, a suscipit nulla elit ac nulla.", "3993556136", "Linge" },
                { new Guid("2aa9e2a1-fb86-4d5a-8c2b-425db4e81fd9"), new DateOnly(2007, 10, 30), null, null, null, "9397 Eliot Parkway", "Gratia", "Pellentesque ultrices mattis odio. Donec vitae nisi.", "6724995845", "Conford" },
                { new Guid("2cbad714-677a-4536-8604-e086da8fbb92"), new DateOnly(2001, 6, 17), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "cantosik23@huffingtonpost.com", "Female", null, "Candra", null, "7015362116", "Antosik" },
                { new Guid("2eefd227-babf-4dad-b201-b8dad01e376e"), new DateOnly(2006, 9, 27), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "ccoleson13@samsung.com", "Female", null, "Coralyn", "Duis mattis egestas metus. Aenean fermentum. Donec ut mauris eget massa tempor convallis.", "9954496936", null },
                { new Guid("2f1417e5-6e24-4506-9036-a84bd2a2fe5f"), new DateOnly(2005, 5, 29), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "obeynke10@icq.com", "Other", "10 Lillian Drive", "Opaline", "Etiam justo. Etiam pretium iaculis justo. In hac habitasse platea dictumst.", "3522744298", "Beynke" },
                { new Guid("31b0458c-8117-4b78-a206-fdb1b4825482"), new DateOnly(1995, 2, 16), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "eanderbruggew@privacy.gov.au", "NonBinary", "67 Bellgrove Plaza", "Edward", "In blandit ultrices enim. Lorem ipsum dolor sit amet, consectetuer adipiscing elit.", "8653762400", "Anderbrugge" },
                { new Guid("3321ed3d-8e89-42b6-999c-030e9fc0607d"), new DateOnly(1997, 1, 2), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "thechlinz@shutterfly.com", "Male", "90 Rigney Plaza", "Thedrick", "Fusce posuere felis sed lacus. Morbi sem mauris, laoreet ut, rhoncus aliquet, pulvinar sed, nisl. Nunc rhoncus dui vel sem.", "4168838891", null },
                { new Guid("33952527-d0a2-478c-801d-f5cb5992ffdc"), new DateOnly(1998, 1, 4), new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "hchalfants@smh.com.au", "Male", "75304 Bunting Drive", "Harold", "Morbi odio odio, elementum eu, interdum eu, tincidunt in, leo. Maecenas pulvinar lobortis est.", "7809531020", "Chalfant" },
                { new Guid("361de8d9-fbee-44b5-9b8f-68e044d9ddba"), new DateOnly(2003, 6, 21), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), null, "Other", "14989 Portage Lane", "Eudora", "Donec posuere metus vitae ipsum.", "7953177920", "Gulliford" },
                { new Guid("3a16c9dd-0000-4a37-94c0-d4bf45b816eb"), new DateOnly(2007, 9, 6), null, "bpoynzer11@myspace.com", "Other", "8131 Rigney Lane", "Blondie", null, "8844252787", "Poynzer" },
                { new Guid("3b8a4df0-6e27-4fd8-b9c4-bfb5cfd0ab56"), new DateOnly(2006, 4, 6), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "jtieraney2b@altervista.org", null, "4782 Stuart Plaza", "Jacobo", "Sed sagittis.", "3945598660", "Tieraney" },
                { new Guid("3bc2f53c-43d5-4f4c-a598-32775db562fa"), new DateOnly(2004, 12, 8), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "fkingcott1a@businesswire.com", "Other", null, "Flossy", "Morbi porttitor lorem id ligula.", "2271708017", "Kingcott" },
                { new Guid("3cb809e5-c53d-4c98-bc8e-968c5c6332da"), new DateOnly(2000, 8, 1), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "ckeizman1p@devhub.com", "NonBinary", "830 Sage Crossing", "Christoph", "Integer ac neque. Duis bibendum. Morbi non quam nec dui luctus rutrum.", "9372871525", "Keizman" },
                { new Guid("3d709bbb-0314-4b61-8c88-45795080d0d4"), new DateOnly(2000, 9, 6), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "iangrock2f@stumbleupon.com", "NonBinary", "64336 Hayes Trail", "Inger", "Pellentesque ultrices mattis odio.", "7768215841", "Angrock" },
                { new Guid("3d9385fc-2265-4f60-a83a-80056e442a2f"), new DateOnly(2005, 5, 14), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "gbauldry1o@umich.edu", "Female", "67364 Trailsway Court", "Gayle", "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Proin risus.", "2176658794", "Bauldry" },
                { new Guid("42e757b8-be70-438d-be24-1d9eb469701b"), new DateOnly(2000, 10, 31), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "gtayler24@intel.com", "Female", "46466 Morrow Lane", "Gabriel", null, "1715062783", "Tayler" },
                { new Guid("4abcd583-2001-4a1a-b465-ee0e5882f5f8"), new DateOnly(2000, 8, 30), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "rconnerry2l@spiegel.de", "Male", "0261 Cambridge Parkway", "Row", "Duis ac nibh. Fusce lacus purus, aliquet at, feugiat non, pretium quis, lectus. Suspendisse potenti.", "5418399623", "Connerry" },
                { new Guid("4cc7f015-e6d6-4561-931d-9fc51e2bbcd4"), new DateOnly(2001, 11, 20), null, "jbatchan1l@admin.ch", null, "6620 Hoard Point", "Julius", null, "4385132114", "Batchan" },
                { new Guid("4d2011cb-9d57-451d-93e9-ebb53b54b894"), new DateOnly(2006, 11, 24), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "tchadwick2@devhub.com", "Other", "49970 Steensland Parkway", "Tierney", "Curabitur at ipsum ac tellus semper interdum. Mauris ullamcorper purus sit amet nulla. Quisque arcu libero, rutrum ac, lobortis vel, dapibus at, diam.", null, null },
                { new Guid("4fd41897-5bf2-4e32-8a11-ee17d48495d2"), new DateOnly(1997, 7, 16), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "ccayley14@diigo.com", null, "72455 Eastlawn Road", "Cesare", "Maecenas leo odio, condimentum id, luctus nec, molestie sed, justo.", "4412566840", "Cayley" },
                { new Guid("513d35cf-4e86-4fd3-a7a9-ce12935021b6"), null, new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "jdodge27@washingtonpost.com", "NonBinary", "73083 Quincy Parkway", "Jannelle", "In tempor, turpis nec euismod scelerisque, quam turpis adipiscing lorem, vitae mattis nibh ligula nec sem.", null, "Dodge" },
                { new Guid("525a7619-657b-4118-a0ec-0295c6fe9a98"), new DateOnly(2003, 3, 6), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "nkroon1k@vkontakte.ru", "Other", "9437 Kim Place", "Nell", "Fusce congue, diam id ornare imperdiet, sapien urna pretium nisl, ut volutpat sapien arcu sed augue. Aliquam erat volutpat.", "6902648676", "Kroon" },
                { new Guid("52de09a6-466e-4bf7-ab1d-edf14c018d39"), new DateOnly(2002, 11, 6), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "wcomolliy@ocn.ne.jp", "Male", "43 Delaware Parkway", "Winni", "Maecenas tristique, est et tempus semper, est quam pharetra magna, ac consequat metus sapien ut nunc. Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae; Mauris viverra diam vitae quam.", null, "Comolli" },
                { new Guid("5472dd82-6da3-4810-91ec-e70600fe780f"), new DateOnly(1995, 7, 1), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "mlillicrop2o@addthis.com", "Other", "9854 Roxbury Road", "Mamie", "Duis consequat dui nec nisi volutpat eleifend. Donec ut dolor.", "7936062466", "Lillicrop" },
                { new Guid("54908838-3b91-469b-b0f1-fe13a72e9ba8"), null, new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "egenike1w@wisc.edu", "Female", "4 Waywood Junction", "Ernesta", "Morbi a ipsum. Integer a nibh. In quis justo.", "1634236956", "Genike" },
                { new Guid("55b14863-a1ca-48e6-9fcd-a1199a95aa82"), new DateOnly(2001, 4, 17), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "echapman1i@macromedia.com", "Female", "2 Dottie Pass", "Emanuel", "Nulla nisl. Nunc nisl.", "1549895585", "Chapman" },
                { new Guid("5b7ab035-2c3c-48a1-beeb-148f18358d92"), new DateOnly(2004, 6, 7), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "rebournet@twitpic.com", "Female", "580 Thierer Crossing", "Rollin", "Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae; Duis faucibus accumsan odio.", null, "Ebourne" },
                { new Guid("5d55c990-9a25-4feb-8ce8-c4aa120d5611"), new DateOnly(2006, 9, 7), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "smccann0@behance.net", "NonBinary", "99947 Karstens Point", "Stefania", "Nulla suscipit ligula in lacus. Curabitur at ipsum ac tellus semper interdum. Mauris ullamcorper purus sit amet nulla.", "7484674513", "McCann" },
                { new Guid("5f332352-edca-40a4-ac5a-905d691e2e41"), new DateOnly(1995, 9, 16), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "rsymcock2h@smugmug.com", "Male", "9439 Morning Hill", "Reinaldo", "Morbi vestibulum, velit id pretium iaculis, diam erat fermentum justo, nec condimentum neque sapien placerat ante. Nulla justo.", "7814652780", "Symcock" },
                { new Guid("62cd1dce-0e3e-40a1-a36b-d121d2b43165"), new DateOnly(1999, 3, 15), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "slomaz1@state.tx.us", "Other", "242 Fallview Park", "Sandro", null, null, "Lomaz" },
                { new Guid("631f6026-979f-4bfd-b2e6-7cda5bbd45a0"), new DateOnly(1999, 4, 20), null, "jmcclaughlin1z@pbs.org", "Other", "7 Bunker Hill Avenue", "Jenica", null, null, "McClaughlin" },
                { new Guid("6469497e-2e7a-4dc8-b2fc-e36fd87838eb"), null, new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "apenas2d@theguardian.com", "Female", "62725 Tony Pass", "Alphard", null, "3172981703", "Penas" },
                { new Guid("663aa423-ac94-40f1-afc1-10e92dd230ec"), new DateOnly(2001, 1, 8), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "ishere25@adobe.com", "NonBinary", "8 Steensland Center", "Irwinn", "Pellentesque at nulla.", "7876197446", "Shere" },
                { new Guid("680aaaa0-e774-4cef-9c90-5d4cac60d79f"), new DateOnly(2007, 2, 19), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "dradbonep@tripadvisor.com", "Male", "864 Dexter Point", "Dena", "Praesent lectus. Vestibulum quam sapien, varius ut, blandit non, interdum in, ante. Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae; Duis faucibus accumsan odio.", "2006122373", "Radbone" },
                { new Guid("6c7438ec-7082-4b53-af42-7baa9c6e3f0e"), new DateOnly(2002, 11, 21), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "hgodbald1n@nbcnews.com", "Other", "997 Rigney Parkway", "Hallie", "Quisque erat eros, viverra eget, congue eget, semper rutrum, nulla.", null, "Godbald" },
                { new Guid("729f8893-b783-4db2-8582-1f9b127af820"), new DateOnly(1996, 3, 7), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "tsedcoler@123-reg.co.uk", null, null, "Trip", "Aenean sit amet justo. Morbi ut odio.", "5388887774", "Sedcole" },
                { new Guid("73d4b7f9-15a7-4fb7-b70b-1b71e8530ae8"), null, new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "tmayho2c@ebay.co.uk", null, null, "Tim", "Aenean fermentum. Donec ut mauris eget massa tempor convallis.", "7552452972", "Mayho" },
                { new Guid("7a093cf3-ae7a-4fad-8d08-130db72b7b4b"), new DateOnly(2005, 12, 28), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), null, "Other", "6 Havey Terrace", "Isidoro", "In hac habitasse platea dictumst. Aliquam augue quam, sollicitudin vitae, consectetuer eget, rutrum at, lorem.", "4987331039", "Sollime" },
                { new Guid("7aef4321-a8cf-42ae-9d7f-98290554b0b5"), new DateOnly(1995, 9, 6), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "ladolphine22@youtu.be", "NonBinary", "93 Harper Crossing", "Lelah", null, "7344175118", "Adolphine" },
                { new Guid("808e7f73-bf3d-4ae8-a8db-e23ae607f32e"), null, new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "gaggotti@buzzfeed.com", "Male", "9395 Spohn Pass", "Guillemette", "Suspendisse ornare consequat lectus.", "4105705103", "Aggott" },
                { new Guid("80ce94e3-624a-4af3-b74b-645e3c6dc652"), new DateOnly(2004, 1, 11), null, "ascimonil@shutterfly.com", "Female", "765 Calypso Plaza", "Aldrich", "Integer a nibh.", "2976020231", "Scimoni" },
                { new Guid("82de4f94-dbad-4ab2-91dc-77016c0cb237"), new DateOnly(1995, 7, 27), new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "mbingham2e@ed.gov", "Male", "12 Old Gate Place", "Manda", "Mauris enim leo, rhoncus sed, vestibulum sit amet, cursus id, turpis. Integer aliquet, massa id lobortis convallis, tortor risus dapibus augue, vel accumsan tellus nisi eu orci. Mauris lacinia sapien quis libero.", "7021734690", "Bingham" },
                { new Guid("83aa212f-f3a1-422a-8999-7f668160a67d"), new DateOnly(1995, 5, 15), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), null, "Other", null, "Modesta", "Nullam varius. Nulla facilisi. Cras non velit nec nisi vulputate nonummy.", "2414744487", "Comettoi" },
                { new Guid("8961f33f-a578-4aba-9dda-dbf4100f8e57"), new DateOnly(2002, 7, 6), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "bmillichap2k@ustream.tv", "Other", "368 Bashford Pass", "Buiron", "Mauris ullamcorper purus sit amet nulla. Quisque arcu libero, rutrum ac, lobortis vel, dapibus at, diam.", null, null },
                { new Guid("8c9bcb00-1e98-4593-92d1-c70f361bdfc5"), new DateOnly(2001, 3, 31), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "clander1b@comsenz.com", "Female", null, "Collen", "Etiam vel augue.", "7806884628", "Lander" },
                { new Guid("8db24a1d-c954-48e3-8dd5-f531bf855eba"), new DateOnly(2007, 10, 2), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "mmchaffy1f@ucoz.com", "NonBinary", "24257 Ryan Drive", "Manon", "Suspendisse potenti. Nullam porttitor lacus at turpis. Donec posuere metus vitae ipsum.", "4478950448", "McHaffy" },
                { new Guid("8fa8041f-8ec6-48d1-acc4-9e9d0987bdf5"), new DateOnly(1997, 1, 15), null, "rnorvel19@printfriendly.com", "NonBinary", "309 Sommers Way", "Reina", "Mauris sit amet eros. Suspendisse accumsan tortor quis turpis.", "9462957091", "Norvel" },
                { new Guid("9183e7f9-1bab-42af-89e7-27dc8a75d691"), new DateOnly(1995, 11, 23), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "dnewlands1j@mashable.com", "NonBinary", "820 East Park", "Delcina", "In hac habitasse platea dictumst. Morbi vestibulum, velit id pretium iaculis, diam erat fermentum justo, nec condimentum neque sapien placerat ante.", "7444209822", "Newlands" },
                { new Guid("982ba60d-7567-4d74-978e-cd191b73ec1b"), new DateOnly(1999, 4, 29), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "plillimanm@devhub.com", "Female", "38 Hovde Place", "Prudy", "In hac habitasse platea dictumst. Morbi vestibulum, velit id pretium iaculis, diam erat fermentum justo, nec condimentum neque sapien placerat ante. Nulla justo.", "8248931013", "Lilliman" },
                { new Guid("9869ca30-62bf-46ce-9030-529ce58fe9b0"), new DateOnly(2007, 8, 27), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "hsymonds2r@feedburner.com", "Female", "617 Browning Road", "Harri", null, "5129044165", null },
                { new Guid("9eed68e6-eca8-4d67-a3c7-4a8020c563fb"), new DateOnly(2002, 8, 21), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "claysonv@blogspot.com", "Male", "1206 Basil Avenue", "Chrystel", "Duis bibendum, felis sed interdum venenatis, turpis enim blandit mi, in porttitor pede justo eu massa. Donec dapibus. Duis at velit eu est congue elementum.", null, "Layson" },
                { new Guid("a20f2fc8-0408-4272-b7f5-006d6a326c6c"), new DateOnly(2000, 4, 28), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), "kmanterfield1c@alexa.com", "Other", "62459 Golden Leaf Plaza", "Kirstin", "Nunc nisl. Duis bibendum, felis sed interdum venenatis, turpis enim blandit mi, in porttitor pede justo eu massa. Donec dapibus.", "3466098841", "Manterfield" },
                { new Guid("a4f3bc18-3a23-4f7b-898d-dedb703d676c"), new DateOnly(1999, 9, 6), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "mkytley1m@wikispaces.com", null, "13831 Michigan Crossing", "Marya", null, "3028713381", "Kytley" },
                { new Guid("ae5f8076-e747-46f3-a28f-6ce9d72c0dde"), new DateOnly(1999, 4, 13), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "rdunbobin7@blogtalkradio.com", "Female", null, "Rolland", "In est risus, auctor sed, tristique in, tempus sit amet, sem.", "8644099825", "Dunbobin" },
                { new Guid("b11e4d04-e27b-40ce-8df9-45800d45d8b4"), new DateOnly(2003, 5, 1), null, "gkidstonek@ebay.co.uk", null, "9845 Anhalt Street", "Gwenette", "Donec quis orci eget orci vehicula condimentum. Curabitur in libero ut massa volutpat convallis.", "3443684953", null },
                { new Guid("b615dc33-bb5d-43b9-aac0-555542506386"), new DateOnly(1996, 4, 15), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "amcclure26@artisteer.com", "Female", "98660 Susan Terrace", "Amye", "Etiam vel augue. Vestibulum rutrum rutrum neque.", "1497798016", "McClure" },
                { new Guid("b9036d07-d926-4564-aa7b-4b5632a178f7"), new DateOnly(1995, 6, 1), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "rmainson8@jalbum.net", null, null, "Raynor", "Duis consequat dui nec nisi volutpat eleifend.", "2683830873", "Mainson" },
                { new Guid("b9249c77-aa1b-4328-9203-8284071ce0bc"), new DateOnly(2002, 2, 5), new Guid("4ee23b35-1855-454d-a648-80161104238b"), null, null, "44405 Cottonwood Alley", "Neile", "Proin eu mi. Nulla ac enim. In tempor, turpis nec euismod scelerisque, quam turpis adipiscing lorem, vitae mattis nibh ligula nec sem.", "2114422229", "Jerromes" },
                { new Guid("b9f286c2-abbc-4799-9e49-1ab4dfdb0946"), new DateOnly(2004, 10, 21), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "cpurdom2n@blogger.com", "Male", null, "Candra", "In hac habitasse platea dictumst.", "4892617890", "Purdom" },
                { new Guid("ba7961e3-eb20-48e1-b357-276ea4e5a293"), new DateOnly(2003, 10, 30), new Guid("b17ea044-be46-4cba-bb03-d50219768bec"), null, null, null, "Almira", "Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Etiam vel augue. Vestibulum rutrum rutrum neque.", "5286087355", "De Coursey" },
                { new Guid("bae2feb4-1a67-44ed-8e08-7bd4fa637e7f"), new DateOnly(2003, 8, 8), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "cmeredith4@wikipedia.org", "NonBinary", "4421 Shopko Crossing", "Claribel", "Suspendisse potenti. Cras in purus eu magna vulputate luctus. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus.", "8443735454", "Meredith" },
                { new Guid("bb735d30-3c6a-4b6b-9a28-5971b01a46cb"), new DateOnly(2000, 11, 18), null, "dwharfe12@elpais.com", null, "41 Dovetail Pass", "Dietrich", "Nam nulla.", "8989411355", null },
                { new Guid("bbdd5870-9530-487b-8228-88ee559b970f"), new DateOnly(1996, 1, 18), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "cwalthew2g@squidoo.com", "Other", "13115 Roth Place", "Corilla", "Duis bibendum. Morbi non quam nec dui luctus rutrum.", "6669307422", "Walthew" },
                { new Guid("bdaac690-9f97-42be-839b-24de38f08173"), new DateOnly(1999, 10, 5), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "bcowlard17@yolasite.com", "Male", "84 Hanson Crossing", "Barby", "Maecenas rhoncus aliquam lacus.", "9656327847", "Cowlard" },
                { new Guid("bdf7dc3d-c567-40eb-b01a-f524041249ee"), new DateOnly(1996, 11, 18), null, "jsudworth1q@aboutads.info", "Female", "91 Anhalt Terrace", "Jenifer", "Nunc purus.", "4425225284", null },
                { new Guid("cb5b8c65-54bf-4a36-ae97-0b759be99716"), new DateOnly(1997, 1, 16), new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "wroggieri3@youtu.be", "Male", "18 Spaight Center", "Wilbur", "Phasellus id sapien in sapien iaculis congue. Vivamus metus arcu, adipiscing molestie, hendrerit at, vulputate vitae, nisl. Aenean lectus.", "1928647017", "Roggieri" },
                { new Guid("cebd17bf-61be-46b2-a4e4-9e2613f5f95c"), new DateOnly(2000, 5, 19), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "tswitsurg@i2i.jp", "Male", "167 Helena Alley", "Taffy", null, "3961659391", "Switsur" },
                { new Guid("d02a7149-a91a-4b82-b202-8ffede8d9081"), new DateOnly(1999, 6, 25), new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "ffazzioli16@blogs.com", "NonBinary", "9362 David Hill", "Fidelio", "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Proin risus.", "4438926386", "Fazzioli" },
                { new Guid("d1465280-ebd3-4a84-947a-35250cc2d684"), new DateOnly(2004, 5, 1), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "zsealy29@arizona.edu", "Male", "78 Paget Parkway", "Zelda", "Aenean lectus. Pellentesque eget nunc.", "8802820059", "Sealy" },
                { new Guid("d216aa2c-775c-4251-9ed2-f510b37102b2"), null, new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), "rrimell18@behance.net", "Male", "868 Mitchell Hill", "Reggie", "Etiam justo. Etiam pretium iaculis justo.", "8313349825", "Rimell" },
                { new Guid("d5509b77-cddb-4ef9-b01c-ddf62ce0781c"), new DateOnly(2000, 5, 16), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "vhoundson1u@printfriendly.com", "Male", "8832 Lindbergh Trail", "Vilma", "Phasellus sit amet erat. Nulla tempus.", "5681873493", "Houndson" },
                { new Guid("d67fa3ea-aa38-48fc-8c71-4dbd9278f6d5"), new DateOnly(1999, 6, 17), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "cwhitton1e@time.com", "Male", "6324 Chinook Pass", "Cathe", "Vivamus metus arcu, adipiscing molestie, hendrerit at, vulputate vitae, nisl. Aenean lectus.", "8245756971", "Whitton" },
                { new Guid("d9f3aa9f-da66-4950-b388-4a939e449f20"), new DateOnly(2000, 9, 14), new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "sbesnardeauq@sitemeter.com", "Other", "98 Walton Point", "Saw", "Phasellus in felis. Donec semper sapien a libero. Nam dui.", "5124842145", "Besnardeau" },
                { new Guid("da2f22c8-fdaf-410a-8aa6-d2b7621c02fd"), new DateOnly(1997, 11, 28), new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), "akew2j@skype.com", "NonBinary", "4322 Milwaukee Court", "Ariadne", "Duis aliquam convallis nunc. Proin at turpis a pede posuere nonummy.", "6846297967", "Kew" },
                { new Guid("e121c9db-2d17-4c40-ad86-e7ef0edbae0f"), null, null, "pquiddington1r@goo.gl", "Other", "6 International Plaza", "Patrice", null, "2129922132", "Quiddington" },
                { new Guid("e1e32470-68fc-468a-bc6e-5b8ef18068e9"), new DateOnly(1999, 8, 21), new Guid("8e67b72c-52d0-4716-91a3-b44a2b26fbd1"), "ipencott2q@bloomberg.com", "Other", "4 Farragut Crossing", "Innis", null, "5342305191", "Pencott" },
                { new Guid("ecabc8fd-a675-4c25-b522-b02e2bdb0de7"), new DateOnly(2001, 1, 1), new Guid("4ee23b35-1855-454d-a648-80161104238b"), null, "Male", "9822 Columbus Way", "Alfred", "Aliquam erat volutpat.", "3211476808", "Cadney" },
                { new Guid("ee9d64d6-21f5-4619-a8fc-abe9ad6123d8"), new DateOnly(2005, 12, 21), new Guid("8733ac5e-3bdc-46d2-88a3-cbac4246b225"), "blambethc@seesaa.net", "NonBinary", "77 Northwestern Trail", "Brandise", "Nam ultrices, libero non mattis pulvinar, nulla pede ullamcorper augue, a suscipit nulla elit ac nulla.", "4096614456", "Lambeth" },
                { new Guid("f06d6463-da31-44bd-80d1-aa57abaad1fd"), new DateOnly(2001, 6, 20), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), null, "Male", null, "Leanora", "Nunc rhoncus dui vel sem.", null, "Audry" },
                { new Guid("f1dc0607-3db3-4a20-96e1-f5743cec9a5c"), new DateOnly(2006, 9, 4), new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), "vthying1y@princeton.edu", "NonBinary", "7 Petterle Park", "Valida", "Nulla mollis molestie lorem.", "6065371586", "Thying" },
                { new Guid("f255e100-9dc6-46b4-b37e-7cc212884853"), new DateOnly(1996, 10, 15), new Guid("9e0ebaaa-e5b1-4438-84b2-267d6da83c27"), "bmcilenna6@exblog.jp", "Other", "75479 Valley Edge Road", "Bone", "Vestibulum sed magna at nunc commodo placerat. Praesent blandit.", "4004513142", "McIlenna" },
                { new Guid("f2e0616e-93da-44f4-a332-dc74525ab8e2"), new DateOnly(1995, 5, 5), new Guid("e561888a-3784-45a7-a241-0e5608f968ed"), "jdanilyuk15@apache.org", "Other", "9637 Farmco Terrace", "Jesse", "Integer ac neque. Duis bibendum. Morbi non quam nec dui luctus rutrum.", "3443577639", "Danilyuk" },
                { new Guid("f3a2f241-94d7-4afa-aee4-5d27fdb57c37"), new DateOnly(2006, 7, 10), new Guid("abbf7321-380d-4a90-adf6-7610f70001dc"), "mdutch1s@senate.gov", "NonBinary", "61 Sundown Avenue", "Mitchell", "Praesent blandit. Nam nulla.", "1189878161", "Dutch" },
                { new Guid("f3a38437-64d2-4fd3-9b26-676b2e372e46"), new DateOnly(2003, 11, 21), null, "ccopestake1g@sun.com", "Other", "384 Brentwood Way", "Cchaddie", "In eleifend quam a odio.", "2236273767", "Copestake" },
                { new Guid("f8351716-a431-431a-8d9a-2fc1b7126296"), new DateOnly(1998, 2, 7), null, "imatzkaitise@histats.com", "Other", null, "Ingemar", "Quisque porta volutpat erat. Quisque erat eros, viverra eget, congue eget, semper rutrum, nulla. Nunc purus.", "5298571171", "Matzkaitis" },
                { new Guid("f8c7d321-f8ba-4464-8d8a-7f3ccfe017a6"), new DateOnly(2004, 6, 7), new Guid("4ce62581-96ad-4ce1-82b6-d3e9132736e8"), "rpatria1v@lulu.com", null, null, "Ruthann", "Integer ac neque.", "5353438676", "Patria" },
                { new Guid("fb24a6b4-ee35-4381-87b0-e12408a656c6"), new DateOnly(2002, 5, 15), new Guid("4ee23b35-1855-454d-a648-80161104238b"), "hjeffery1h@google.pl", "Other", "9259 Stuart Center", "Hermie", "Aliquam sit amet diam in magna bibendum imperdiet. Nullam orci pede, venenatis non, sodales sed, tincidunt eu, felis.", "3631259730", "Jeffery" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "country");

        migrationBuilder.DropTable(
            name: "person");
    }
}
