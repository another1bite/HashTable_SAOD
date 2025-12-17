using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashTable_SAOD
{
    internal class PhoneHashTable : IEnumerable<Subscriber>
    {
        private List<Subscriber>[] _buckets;
        private readonly int[] _coefficients;
        private bool isExtendable;
        public int N => _buckets.Length;
        public int Count { get; private set; }
        public double LoadFactor => (double)Count / N;

        public PhoneHashTable(int[] coefficients, int length = 100, bool isExtendable = false)
        {
            _coefficients = coefficients;
            _buckets = new List<Subscriber>[length];
            Count = 0;
            this.isExtendable = isExtendable;
        }

        private int GetHash(string phoneNumber)
        {
            if (phoneNumber.Length != _coefficients.Length)
                throw new ArgumentException("Длина номера телефона должна совпадать с количеством коэффициентов");

            if (_coefficients.Length != 5)
                throw new ArgumentException("Количество коэффициентов должно равняться 5");

            int sum = 0;
            for (int i = 0; i < phoneNumber.Length; i++)
            {
                int digit = phoneNumber[i] - '0';
                sum += _coefficients[i] * digit;
            }
            return sum % N;
        }

        private int GetHashForNewTable(string phoneNumber, List<Subscriber>[] new_buckets)
        {
            if (phoneNumber.Length != _coefficients.Length)
                throw new ArgumentException("Длина номера телефона должна совпадать с количеством коэффициентов");

            if (_coefficients.Length != 5)
                throw new ArgumentException("Количество коэффициентов должно равняться 5");

            int sum = 0;
            for (int i = 0; i < phoneNumber.Length; i++)
            {
                int digit = phoneNumber[i] - '0';
                sum += _coefficients[i] * digit;
            }
            return sum % new_buckets.Length;
        }

        public void Add(Subscriber subscriber)
        {
            int index = GetHash(subscriber.PhoneNumber);
            _buckets[index] ??= new List<Subscriber>();

            int foundIndex = _buckets[index].FindIndex(0, elem => elem.PhoneNumber == subscriber.PhoneNumber);
            if (foundIndex != -1)
            {
                _buckets[index][foundIndex] = subscriber;
            }
            else
            {
                _buckets[index].Add(subscriber);
                Count++;
            }

            ExtendTable();
        }
        private int GetNextSize(int currentSize)
        {
            int newSize = currentSize * 2;
            while (!PrimeGenerator.IsPrime(newSize))
            {
                newSize++;
            }
            return newSize;
        }

        private void AddToNewTable(Subscriber subscriber, List<Subscriber>[] new_buckets)
        {
            int index = GetHashForNewTable(subscriber.PhoneNumber, new_buckets);
            new_buckets[index] ??= new List<Subscriber>();

            int foundIndex = new_buckets[index].FindIndex(0, elem => elem.PhoneNumber == subscriber.PhoneNumber);
            if (foundIndex != -1)
            {
                new_buckets[index][foundIndex] = subscriber;
            }
            else
            {
                new_buckets[index].Add(subscriber);
                Count++;
            }
        }

        private void ExtendTable()
        {
            if (LoadFactor < 0.7 || !isExtendable)
                return;

            int newSize = GetNextSize(N);
            List<Subscriber>[] new_buckets = new List<Subscriber>[newSize];
            foreach (var sub in this)
            {
                AddToNewTable(sub, new_buckets);
            }

            _buckets = new_buckets;
        }

        public bool Remove(Subscriber subscriber)
        {
            int index = GetHash(subscriber.PhoneNumber);

            if (_buckets[index] == null)
                return false;

            bool removed = _buckets[index].Remove(subscriber);
            if (removed) Count--;
            return removed;
        }

        public bool Remove(string phoneNumber)
        {
            Subscriber subscriber = Find(phoneNumber);
            return subscriber != null && Remove(subscriber);
        }

        public Subscriber Find(string phoneNumber)
        {
            int index = GetHash(phoneNumber);

            if (_buckets[index] == null)
                return null;

            return _buckets[index].FirstOrDefault(s => s.PhoneNumber == phoneNumber);
        }

        public int[] GetCollisionStats()
        {
            int[] stats = new int[N];

            for (int i = 0; i < N; i++)
            {
                stats[i] = _buckets[i]?.Count ?? 0;
            }

            return stats;
        }

        public override string ToString()
        {
            var result = new List<string>();

            //for (int i = 0; i < N; i++)
            //{
            //    if (_buckets[i] != null && _buckets[i].Count > 0)
            //    {
            //        result.AddRange(_buckets[i].Select(subscriber => subscriber.ToString()));
            //    }
            //}

            foreach (var sub in this)
            {
                result.Add(sub.ToString());
            }

            return string.Join(Environment.NewLine, result);
        }

        public IEnumerator<Subscriber> GetEnumerator()
        {
            for (int i = 0; i < N; i++)
            {
                if (_buckets[i] != null && _buckets[i].Count > 0)
                {
                    for (int j = 0; j < _buckets[i].Count; j++)
                    {
                        yield return _buckets[i][j];
                    }

                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
