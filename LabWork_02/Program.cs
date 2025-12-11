using LabWork_02;

string path = "../../../data/MOCK_DATA.csv";
var reader = new StreamReader(path);

string line = reader.ReadLine(), username, password, email;
int age;
string[] words;

int resultTrue=0, resultFalse=0;
var user = new User();

for(int i =0;i<1000;i++)
{
    line = reader.ReadLine();
    Console.WriteLine(line);
    words = line.Split(',');

    username = words[0];
    password = words[1];
    email = words[3];
    try
    {
        age = Convert.ToInt32(words[2]);
    }
    catch
    {
        age = 0;
    }

    //Console.WriteLine($"username:{username}\npassword:{password}\nage:{age}\nemail:{email}");
    Console.WriteLine($"result: {user.ValidateUser(username, password, age, email)}\n");
    if (user.ValidateUser(username, password, age, email))
        resultTrue++;
    else resultFalse++;
};
    Console.WriteLine($"\ntrue/false\n{resultTrue}/{resultFalse}");