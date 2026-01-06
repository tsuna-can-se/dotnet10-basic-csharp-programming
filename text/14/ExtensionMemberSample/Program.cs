using ExtensionMemberSample;

decimal value1 = 1200;
Console.WriteLine(value1.ToJPNYen()); // output: ¥1,200

decimal value2 = decimal.ParseJPNYen("5,500円");
Console.WriteLine(value2); // output: 5500
Console.WriteLine(value2.Length); // output: 4
