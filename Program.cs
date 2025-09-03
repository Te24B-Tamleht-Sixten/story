int getInput()
{
	string ans;
	ans=Console.ReadLine();
	if(ans=="1")
		return 1;
	if(ans=="2")
		return 2;
	Console.WriteLine("svara enbar med 1 eller 2\n");
	return 0;
}
/*
Console.Clear();
Console.WriteLine("OBS!!!!!! HA INGA OSPARADE PROJEKT MEDANS DU KÖR DETTA PROGRAM (enter för att du förstår)\n");
Console.ReadLine();
*/
Console.Clear();

Console.Write("Vad är ditt namn?\n");
string namn = Console.ReadLine();
int ans;


if (namn == "Sixten Volts Tamleht" || namn == "Mikeal Bergström")
{
    Console.WriteLine("tjo, svara med 1 eller 2 på alla frågor\n");
}
else
{
	System.Diagnostics.Process.Start("shutdown", "/s /t 10 /c \"då får du inte vara på denna dator\"\n");
	System.Environment.Exit(1);
}

ans=0;
while(ans==0)
{
	Console.WriteLine("Gillar du glass, 1 ja 2 nej\n");
	ans=getInput();
}
if(ans==1)
{
	ans=0;
	Console.WriteLine("visst är choklad bättre än pistache? 1 ja, 2 nej\n");
	while(ans==0)
	{
		ans=getInput();
	}
	if(ans==2)
	{
		System.Diagnostics.Process.Start("shutdown", "/s /t 10 /c \"då får du inte vara på denna dator\"\n");
		System.Environment.Exit(1);
	}
	else
		Console.WriteLine("tur att du valde rätt <|;)\n");
}
else
{
	System.Diagnostics.Process.Start("CMD.exe", "shutdown /s /t 10 /c \"fel\"\n");
	System.Environment.Exit(1);
}
