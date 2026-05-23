1) Duplicate Numbers Exception
الفكرة بتعمل إيه؟

البرنامج بياخد مجموعة أرقام من المستخدم، ولو لقى رقم متكرر بيعمل Exception.

يعني مثلا:
1 2 3 4 2

هنا الرقم 2 متكرر → يحصل Exception.

الكود
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();

        Console.WriteLine("Enter numbers:");

        for (int i = 0; i < 5; i++)
        {
            int num = int.Parse(Console.ReadLine());

            if (numbers.Contains(num))
            {
                throw new Exception("Duplicate number found!");
            }

            numbers.Add(num);
        }

        Console.WriteLine("No duplicates.");
    }
}
شرح سريع
List<int>

دي ليستة بنخزن فيها الأرقام.

Contains(num)

بتشوف الرقم موجود قبل كده ولا لا.

throw new Exception

لو الشرط حصل بيطلع Exception.





===============================================================================================================================================
===============================================================================================================================================
===============================================================================================================================================






2) String Without Vowels Exception
الفكرة بتعمل إيه؟

الميثود تستقبل String، ولو الكلمة مفيهاش حروف علة
a e i o u

يطلع Exception.

الكود
using System;

class Program
{
    static void CheckVowels(string text)
    {
        string vowels = "aeiouAEIOU";

        bool hasVowel = false;

        foreach (char c in text)
        {
            if (vowels.Contains(c))
            {
                hasVowel = true;
                break;
            }
        }

        if (!hasVowel)
        {
            throw new Exception("String does not contain vowels!");
        }

        Console.WriteLine("String contains vowels.");
    }

    static void Main()
    {
        CheckVowels("sky");
    }
}
شرح سريع
foreach

بيلف على كل حرف في الـ string.

vowels.Contains(c)

بيشوف الحرف ده vowel ولا لا.

hasVowel

Flag عشان نعرف لقينا vowel ولا لا.

break

يوقف اللوب أول ما يلاقي vowel.

الخلاصة
الأولى
تمنع تكرار الأرقام.
استخدمنا:
List
Contains
Exception
الثانية
تتأكد إن الـ string فيه vowels.
استخدمنا:
foreach
Contains
Exception
