using System;
using System.Runtime.CompilerServices;

public interface ISchool
{
	public string GetSchool(string school);
}
public interface IGuild
{
	public string GetGuild(string guild);
}
public interface IName : IGuild, ISchool
{
	public string GetName(string name);
}
public class Person :IName
{
	public string name;
	public string guild;
	public string school;



    public Person(string name, string guild, string school)
    {
        this.name = name;
        this.guild = guild;
        this.school = school;
    }
    public string GetName(string name)
    {
        this.name = name;
        return this.name;
    }
    public string GetGuild(string guild)
    {
        this.guild = guild;
        return this.guild;
    }
    public string GetSchool(string school)
    {
        this.school = school;
        return this.school;
    }
}
