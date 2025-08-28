
//1)В единственной строке записан текст.
//Для каждого слова из данного текста подсчитайте, сколько раз оно встречалось в этом тексте ранее.
 //Dictionary<string, int> key1 = new Dictionary<string, int>();
//string text = "one two one tho three";
//int col;
//string temp;
//for (int j = 0; j < text.Split().Length; j++)
//{
//    col = 0;
//    temp = text.Split()[j];
//    for (int i = 0; i < text.Split().Length; i++)
//    {
//        if (temp == text.Split()[i])
//        {
//            col++;
//        }
//    }
//    if (!key1.ContainsKey(temp))
//    {
//        key1.Add(temp, col);
//    }
//}

//foreach (var pair in key1)
//{
//    Console.WriteLine(pair.Key + " = " + pair.Value);
//}

//2) президенты
using static System.Net.Mime.MediaTypeNames;

//Dictionary<string, int> key1 = new Dictionary<string, int>();
//int col = Convert.ToInt32(Console.ReadLine());
//string line;

//for (int i = 0; i < col; i++)
//{
//    line = Console.ReadLine();
//    string s1 = line.Split()[0];
//    int s2 = Convert.ToInt32(line.Split()[1]);

//    if (!key1.ContainsKey(s1))
//    {
//        key1.Add(s1, s2);
//    }
//    else
//    {
//        int value = key1[s1];
//        key1[s1] = value + s2;
//    } 
//}
//foreach (var pair in key1)
//{
//    Console.WriteLine(pair.Key + " = " + pair.Value);
//}


//3) страны и города
Dictionary<string, string> key1 = new Dictionary<string, string>();

int col = Convert.ToInt32(Console.ReadLine());
string line, line2;

for (int i = 0; i < col; i++)
{
    line = Console.ReadLine();
    for (int j = 1; j < line.Split().Length; j++)
    {
        key1.Add(line.Split()[j], line.Split()[0]);
    }
}

List<string> list = new List<string>();

Console.WriteLine("");
int col2 = Convert.ToInt32(Console.ReadLine());

for (int i = 0;i < col2; i++)
{
    line2 = Console.ReadLine();
    list.Add(key1[line2]);
}

Console.WriteLine("");
foreach (var pair in  list)
{
    Console.WriteLine(pair);
}













