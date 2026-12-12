using NeupauerPeterAus2.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace NeupauerPeterAus2.Managers
{
    public class GeneratorManager
    {
        public int IdCounter { get; set; }
        public Random randomizer = new Random(DateTime.Now.Millisecond);
        public List<KdGPSNode> GetGeneratedParcels(int number)
        {

            randomizer = new Random(DateTime.Now.Millisecond);
            IdCounter = 0;
            List<KdGPSNode> nodes = new List<KdGPSNode>();
            for (int i = 1; i <= number; i++)
            {
                Parcel parcel = new Parcel(i, StringGenerator(IntegerGenerator(20)), new GPSPosition(CharGenerator(true), DoubleGenerator(), CharGenerator(false), DoubleGenerator()),
                    new GPSPosition(CharGenerator(true), DoubleGenerator(), CharGenerator(false), DoubleGenerator()), false);
                IdCounter++;
                nodes.Add(new KdGPSNode(parcel.GPSPosition1, IdCounter, parcel));
                IdCounter++;
                nodes.Add(new KdGPSNode(parcel.GPSPosition2, IdCounter, parcel));
            }
            return nodes;
        }


        public List<KdGPSNode> GetGeneratedProperties(int number, int percentage, List<KdGPSNode> parcels)
        {
            List<KdGPSNode> nodes = new List<KdGPSNode>();
            int countDItems = (int)(number * (percentage / 100.0));
            int countItems = number - countDItems;
            Random randomizer = new Random(DateTime.Now.Millisecond);
            GPSPosition gps1, gps2;
            Property property;

            for (int i = 1; i <= number; i++)
            {
                int prob = randomizer.Next(100) + 1;
                if (prob <= percentage)
                {
                    if (parcels.Count > 0)
                    {
                        KdGPSNode alreadyCreated = parcels[IntegerGenerator(parcels.Count)];
                        if (IntegerGenerator(2) == 0)
                        {
                            gps1 = new GPSPosition(CharGenerator(true), DoubleGenerator(), CharGenerator(false), DoubleGenerator());
                            gps2 = new GPSPosition(alreadyCreated.BaseContainer.GPSPosition2);
                            property = new Property(i, StringGenerator(IntegerGenerator(20)), gps1, gps2, true);
                        }
                        else
                        {
                            gps2 = new GPSPosition(CharGenerator(true), DoubleGenerator(), CharGenerator(false), DoubleGenerator());
                            gps1 = new GPSPosition(alreadyCreated.BaseContainer.GPSPosition1);
                            property = new Property(i, StringGenerator(IntegerGenerator(20)), gps1, gps2, true);
                        }
                        nodes.Add(new KdGPSNode(gps1, ++IdCounter, property));
                        nodes.Add(new KdGPSNode(gps2, ++IdCounter, property));
                        property.Parcels.Add(alreadyCreated.BaseContainer as Parcel);
                        Parcel p = alreadyCreated.BaseContainer as Parcel;
                        p.Properties.Add(property);
                        continue;
                    }
                }
                gps1 = new GPSPosition(CharGenerator(true), DoubleGenerator(), CharGenerator(false), DoubleGenerator());
                gps2 = new GPSPosition(CharGenerator(true), DoubleGenerator(), CharGenerator(false), DoubleGenerator());
                property = new Property(i, StringGenerator(IntegerGenerator(20)), gps1, gps2, true);
                IdCounter++;
                nodes.Add(new KdGPSNode(gps1, IdCounter, property));
                IdCounter++;
                nodes.Add(new KdGPSNode(gps2, IdCounter, property));
            }
            return nodes;
        }

        private char CharGenerator(bool value)
        {
            string listOfChars = value ? "NS" : "EW";
            return listOfChars[randomizer.Next(2)];
        }
        private string StringGenerator(int length)
        {
            string listOfLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            char[] newString = new char[length];
            for (int i = 0; i < length; i++)
            {
                newString[i] = listOfLetters[randomizer.Next(listOfLetters.Length)];
            }


            return new string(newString);
        }

        private int IntegerGenerator(int length)
        {
            return randomizer.Next(0, length);
        }

        private double DoubleGenerator()
        {
            return randomizer.NextDouble() * 180;
        }
    }
}
