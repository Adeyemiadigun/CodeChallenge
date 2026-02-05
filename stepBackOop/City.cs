public class City
{
  public string Name { get; set; }
  public string CountryCode { get; set; }
  public int Id { get; set; }
  public string State { get; set; }
  public int Population { get; set; }

  public City(string name, string countryCode, int id, string state, int population)
  {
    Name = name;
    CountryCode = countryCode;
    State = state;
    Population = population;
    Id = id;
  }

  public City Update(string name, string countryCode, string state, int population)
  {
    Name = name;
    CountryCode = countryCode;
    State = state;
    Population = population;
    return this;
  }
  public string ViewInfo()
  {
    return $"Name: {Name} {CountryCode}\n ID: {Id}\n Email: {State}\nDepartment: {Population}";
  }
  public string HintDetails()
  {

    return $"{Name} {CountryCode}";

  }
  public string ViewPopulation()
  {

    return $"CIty: {Name} Population: {Population}";

  }

}
