using System;
using System.ComponentModel.Design;
using System.Text;
class Program
{
    static void Main()
    {
        string sentence = "  Code Academy is a great place to learn programming.  ";

        // 1. Length of the string
        Console.WriteLine("Length of the sentence:" + sentence.Length);


        // 2. ToUpper method
        Console.WriteLine("ToUpper version of sentence:" + sentence.ToUpper());

        // 3. ToLower method
        Console.WriteLine("ToLower version of sentence:" + sentence.ToLower());

        //4. Contains method
        Console.WriteLine("Contains 'great': " + sentence.Contains("great"));

        //5. Substring method
        Console.WriteLine("10 characters from index 5:" + sentence.Substring(5, 10));

        //6. IndexOf method
        Console.WriteLine("Index of 'learn':" + sentence.IndexOf("learn"));

        //7. LastIndexOf method
        Console.WriteLine("LastIndex of 'is':" + sentence.LastIndexOf("is"));

        //8.StartsWith method
        Console.WriteLine("Starts with 'Code':" + sentence.StartsWith("Code"));

        //9. EndsWith method
        Console.WriteLine("Ends with 'makeup':" + sentence.EndsWith("makeup"));

        //10. Trim method
        Console.WriteLine("sentence without spaces:" + sentence.Trim());

        //11. TrimStart method
        Console.WriteLine("Trimmed start of the sentence:" + sentence.TrimStart());

        //12. TrimEnd method
        Console.WriteLine("Trimmed end of the sentence:" + sentence.TrimEnd());

        
        string[] words = sentence.Split(' ');

        //13. Split method
        for (int i = 0; i < words.Length; i++)
        {
            Console.WriteLine("Splited words:" + words[i]);
        }

        //14. Join method
        Console.WriteLine("Joined sentence:" + string.Join("$", words));

        //15. Equals method
        Console.WriteLine("Checking for equals:" + sentence.Equals("Ronaldo is the best footballer"));

        //16. ToString method
        Console.WriteLine("Change to type for sentence:" + sentence.ToString());

        int number = 16092024;
        Console.WriteLine("Change to type for number:" + number.ToString());

        StringBuilder sentenceBuilder = new StringBuilder(sentence);
        Console.WriteLine("Change to type for Sb:" + sentenceBuilder.ToString());

        DateTime now = DateTime.Now;
        Console.WriteLine("Change to type for DateTime:" + now.ToString());

      
        StringBuilder SB = new StringBuilder(sentence);

        //17. Replace method
        SB.Replace("great", "excellent");

        //18. Append method
        SB.Append(" Ceyran");

        //19. Insert method
        SB.Insert(51, "ABC");

        //20. Remove method
        SB.Remove(7, 13);

        Console.WriteLine("Final SB sentence:" + SB.ToString());    

        //21. Clear method
        SB.Clear();
                Console.WriteLine("Cleared sentence:" + SB.ToString());
      
      }
}
