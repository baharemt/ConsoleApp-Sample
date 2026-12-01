۱. کد کامل و پیشنهادی
کد زیر را جایگزین کد فعلی پروژه کن:


csharp

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DotnetPrivacyTransaction
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public decimal Amount { get; set; }
    }

    public class EncryptedTransaction
    {
        public Guid Id { get; set; }
        public byte[] Nonce { get; set; }
        public byte[] CipherText { get; set; }
        public byte[] Tag { get; set; }
    }

    public class EncryptionService
    {
        private readonly byte[] _key;

        public EncryptionService(byte[] key)
        {
            if (key.Length != 32)
                throw new ArgumentException("Key must be 32 bytes.");

            _key = key;
        }

        public EncryptedTransaction Encrypt(Transaction transaction)
        {
            byte[] nonce = RandomNumberGenerator.GetBytes(12);

            byte[] plainText = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(transaction));

            byte[] cipherText = new byte[plainText.Length];
            byte[] tag = new byte[16];

            using (var aes = new AesGcm(_key, 16))
            {
                aes.Encrypt(nonce, plainText, cipherText, tag);
            }

            return new EncryptedTransaction
            {
                Id = transaction.Id,
                Nonce = nonce,
                CipherText = cipherText,
                Tag = tag
            };
        }

        public Transaction Decrypt(EncryptedTransaction data)
        {
            byte[] plainText = new byte[data.CipherText.Length];

            using (var aes = new AesGcm(_key, 16))
            {
                aes.Decrypt(
                    data.Nonce,
                    data.CipherText,
                    data.Tag,
                    plainText);
            }

            return JsonSerializer.Deserialize<Transaction>(
                Encoding.UTF8.GetString(plainText))!;
        }
    }

    public class TransactionRepository
    {
        private readonly List<EncryptedTransaction> _transactions = new();
        private readonly EncryptionService _encryption;

        public TransactionRepository(EncryptionService encryption)
        {
            _encryption = encryption;
        }

        public void Save(Transaction transaction)
        {
            _transactions.Add(_encryption.Encrypt(transaction));
        }

        public IEnumerable<Transaction> GetAll()
        {
            foreach (var item in _transactions)
            {
                yield return _encryption.Decrypt(item);
            }
        }

        public IEnumerable<EncryptedTransaction> GetStoredData()
        {
            return _transactions;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            byte[] key = RandomNumberGenerator.GetBytes(32);

            var encryption = new EncryptionService(key);
            var repo = new TransactionRepository(encryption);

            var t1 = new Transaction
            {
                Id = Guid.NewGuid(),
                Sender = "Ali",
                Receiver = "Sara",
                Amount = 1000
            };

            var t2 = new Transaction
            {
                Id = Guid.NewGuid(),
                Sender = "Nima",
                Receiver = "Reza",
                Amount = 500
            };

            repo.Save(t1);
            repo.Save(t2);

            Console.WriteLine("Encrypted database data:");

            foreach (var item in repo.GetStoredData())
            {
                Console.WriteLine(
                    $"ID: {item.Id}, Data: {Convert.ToBase64String(item.CipherText)}");
            }

            Console.WriteLine("\nDecrypted transactions:");

            foreach (var t in repo.GetAll())
            {
                Console.WriteLine(
                    $"Sender: {t.Sender}, Receiver: {t.Receiver}, Amount: {t.Amount}");
            }
        }
    }
}
