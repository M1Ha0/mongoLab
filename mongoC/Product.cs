using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace mongoC
{
    public class Product
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string? nameProduct { get; set; }

        public double retailPrice { get; set; }
        public double tradePrice { get; set; }
        public string? description { get; set; }
    }
}
