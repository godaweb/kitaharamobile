using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Barcode
{
    public class CheckDigit
    {
        /// <summary>
        ///     モジュラス10/ウェイト3
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public static bool Check(string barcode)
        {
            if (barcode.Length <= 0)
            {
                return false;
            }

            var data = barcode.Substring(0, Math.Min(12, barcode.Length));
            var digit = CalculateModulus10(data);
           
            return barcode[barcode.Length - 1].ToString().Equals(digit.ToString());
        }


        /// <summary>
        ///     モジュラス10/ウェイト3
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public static char CalculateModulus10(string barcode)
        {
            var data = barcode.Substring(0, Math.Min(12, barcode.Length));

            var odd = 0;    // 奇数
            var even = 0;   // 偶数
            for (var i = data.Length - 1; i >= 0; i--)
            {
                if (i % 2 == 1)
                {
                    odd += int.Parse(data.Substring(i, 1));
                }
                else
                {
                    even += int.Parse(data.Substring(i, 1));
                }
            }

            // 奇数を×3する
            odd *= 3;

            // 奇数と偶数列の合計
            var total = odd + even;

            // 合計の1桁目から10を引く
            var digit = 10 - (total % 10);
            if ((total % 10) == 0)
            {
                // 合計値の1桁目が0の時は0
                digit = 0;
            }

            return char.Parse(digit.ToString());
        }


        /// <summary>
        ///     モジュラス16
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public static char CalculateModulus16(string barcode)
        {
            var map = new Dictionary<char, int>()
            {
                { '0', 0 },
                { '1', 1 },
                { '2', 2 },
                { '3', 3 },
                { '4', 4 },
                { '5', 5 },
                { '6', 6 },
                { '7', 7 },
                { '8', 8 },
                { '9', 9 },

                { '-', 10 },
                { '$', 11 },
                { ':', 12 },
                { '/', 13 },
                { '･', 14 },
                { '+', 15 },

                { 'A', 16 },
                { 'B', 17 },
                { 'C', 18 },
                { 'D', 19 },

                { 'a', 16 },
                { 'b', 17 },
                { 'c', 18 },
                { 'd', 19 },
            };

            // 総合計を計算
            var total = 0;
            foreach (var ch in barcode)
            {
                if (map.ContainsKey(ch))
                {
                    total += map[ch];
                }
                else
                {
                    throw new NotSupportedException();
                }
            }

            // 16で割った余りを計算
            var remainder = total % 16;

            // 16から余りを減算
            var subtract = 16 - remainder;

            // 余りが0の場合0
            if (remainder == 0)
            {
                subtract = 0;
            }

            foreach (var ch in map)
            {
                if (ch.Value == subtract)
                {
                    return ch.Key;
                }
            }

            throw new NotSupportedException();
        }
    }
}
