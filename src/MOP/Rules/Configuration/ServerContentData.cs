using System;

namespace MOP.Rules.Configuration
{
internal class ServerContentData
{
	public string ID;

	public DateTime UpdateTime;

	public ServerContentData(string content)
	{
		ID = content.Split(new char[1] { ',' })[0];
		string text = content.Split(new char[1] { ',' })[1];
		int day = int.Parse(text.Split(new char[1] { '.' })[0]);
		int month = int.Parse(text.Split(new char[1] { '.' })[1]);
		int year = int.Parse(text.Split(new char[1] { '.' })[2]);
		UpdateTime = new DateTime(year, month, day);
	}
}
}
