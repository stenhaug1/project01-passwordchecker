Console.WriteLine("What password would you like to check?");
string password = Console.ReadLine();
int passwordlength = password.Length;
if (password == ""){
    Console.WriteLine("Pls enter a password to check");
    
}
else
{
    Console.WriteLine("Checking the password for you now");
}

if (passwordlength < 10 && passwordlength >0 ) 
{
    Console.WriteLine("Password appear to be weak" + " Try making a longer password");
}

else if (passwordlength >= 10)
{
    Console.WriteLine("Password seems to be long enough to be considered strong");
}