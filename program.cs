using System;

public class Car
{
    string brandName;
    string modelType;
    string color;
    int year;

    public Car(string brandName, string modelType, string color, int year){
		this.brandName = brandName;
		this.modelType = modelType;
		this.color = color;
		this.year = year;
    }

    public String DisplayDetails(){
	    return "The name of the car is: " + brandName + ". \nThe model type is: " + modelType + ". \nThe color of the car is: " + color + ". \nThe year of built is: " + year;
	}

	public String GetYear(){
	    return "The year of built is: " + year;
	}

    public String CalculateAge(int currentYear){
        int age = currentYear - year;
        return "The age of the car is: " + age + " years.";
    }

	public static void Main(){
	    Car serena = new Car("Serena", "Nissan", "silver", 2019);
	    Console.WriteLine(serena.DisplayDetails());
	    Console.WriteLine(serena.GetYear());
	    Console.WriteLine(serena.CalculateAge(2026));
	}
}