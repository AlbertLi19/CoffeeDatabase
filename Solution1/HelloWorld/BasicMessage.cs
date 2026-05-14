// <copyright file="BasicMessage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace HelloWorld;
using System;


public class BasicMessageClass
{
    // Field
    private string message;

    // Property
    public string Message
    {
        get { return message; }
        set { message = value; }
    }

    // Default constructor
    public BasicMessageClass()
    {
        message = "Default message";
    }

    // Constructor with parameter
    public BasicMessageClass(string message)
    {
        this.message = message;
    }

    // ShowMessage method
    public void ShowMessage()
    {
        Console.WriteLine(message);
    }
}