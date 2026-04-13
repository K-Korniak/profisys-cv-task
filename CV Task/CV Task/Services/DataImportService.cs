using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using CV_Task.Data;
using CV_Task.Models;

namespace CV_Task.Services
{
    public class DataImportService
    {
        private readonly AppDbContext _context;

        public DataImportService(AppDbContext context)
        {
            _context = context;
        }

        public void ImportFromCSV(string documentPath, string itemsPath)
        {
            //Konfig >> Pierwszy wiersz nagłówki, podział csv ";", ustawienie polskiego formatu dat
            var csvConfig = new CsvConfiguration(new CultureInfo("pl-PL"))
            {
                HasHeaderRecord = true,
                Delimiter = ";"
            };
            using var documentReader = new StreamReader(documentPath);
            using var documentCSV = new CsvReader(documentReader, csvConfig);

            var documents = documentCSV.GetRecords<DocumentModel>().ToList();


            using var ItemReader = new StreamReader (itemsPath);
            using var ItemCSV = new CsvReader(ItemReader, csvConfig);

            var items = ItemCSV.GetRecords<DocumentItem>().ToList();

            if (!_context.Documents.Any())
            {
                _context.Documents.AddRange(documents);
                _context.DocumentItems.AddRange(items);

                _context.SaveChanges();
            }
        }
    }
}
