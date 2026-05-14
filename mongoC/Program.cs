using mongoC;
using MongoDB.Bson;
using MongoDB.Driver;
MongoClient client = new MongoClient("mongodb://localhost:27017");


IMongoDatabase database = client.GetDatabase("Torgovly");
var collections = await database.ListCollectionsAsync();
//foreach (var collection in collections.ToList())
//{
//    Console.WriteLine(collection);
//}
IMongoCollection<BsonDocument> products = database.GetCollection<BsonDocument>("products");

//Product product = new Product
//{
//    nameProduct = "Добрый",
//    retailPrice = 12.00,
//    tradePrice = 10.00,
//    description = "Cola"
//};
//BsonDocument doc = product.ToBsonDocument();
//await products.InsertOneAsync(doc);
List<BsonDocument> li = await products.Find(new BsonDocument()).ToListAsync();
foreach (var user in li)
{
    Console.WriteLine(user);
}
