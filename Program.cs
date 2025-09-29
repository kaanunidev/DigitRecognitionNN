using System.Collections.Generic;
using System;

public class Neuron
{
    private double[,] input;
    public double[] weights;
    public static Random rand = new Random();

    public Neuron() // Nöronların oluşturulması gerekli matrislerin oluşturulması.
    {
        input = new double[5, 5];

        weights = new double[25];

        for (int i = 0; i < weights.Length; i++)
        {
            weights[i] = rand.NextDouble() * 2 - 1;
        }
    }

    public void setİnputs(double[,] input1) // Gönderilen matrislerin input matrisine kopyalanması.
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                input[i, j] = input1[i, j];
            }
        }
    }


    public double Calculate() // Input ve ağırlık değerlerine göre bir sonuç oluşturulması. 
    {
        double output = 0;
        int count = 0;
        for (int i = 0; i < input.GetLength(0); i++)
        {
            for (int j = 0; j < input.GetLength(1); j++)
            {
                output += input[i, j] * weights[count];
                count++;
            }
        }

        return output;
    }
}

public class NeuralNetwork
{
    private Neuron N1;
    private Neuron N2;
    private double learningRate;

    public
        NeuralNetwork(
            double learningRate) // N1 ve N2 nöronlarının oluşturulması ve öğrenme katsayısının dışarıdan atanması.
    {
        N1 = new Neuron();
        N2 = new Neuron();
        this.learningRate = learningRate;
    }

    public void
        setİnputs(double[,] input) // Gönderilen matrisin gerekli hesaplama için N1 ve N2 nöronlarının inputu olarak ayarlanması.
    {
        N1.setİnputs(input);
        N2.setİnputs(input);
    }

    public (double, double) Calculate() // N1 ve N2 nin çıktılarının hesaplanması.
    {
        double outputN1 = N1.Calculate();
        double outputN2 = N2.Calculate();
        return (outputN1, outputN2);
    }

    public void
        Learn(double[,] input, int target) // N1 ve N2 nin işlemler sonucu oluşan ve normalde beklenen değerlerine göre 
                                           // gerekli kıyaslamaları yapan ve gerekliyse ağırlık değerlerini öğrenme katsayısı ile
                                           // toplayan veya çıkaran method.
    {
        setİnputs(input);
        var (outputN1, outputN2) = Calculate();

        // Gönderilen matris 1 i temsil ediyorsa N1 in beklenen değerinin 1 olarak N2 nin 0 olarak atanması
        // veya 2 yi temsil ediyorsa N2 nin beklenen değerinin 1 olarak N1 in 0 olarak atanması 
        int targetN1 = 0;
        int targetN2 = 0;
        if (target == 1)
        {
            targetN1 = 1;
            targetN2 = 0;
        }
        else if (target == 2)
        {
            targetN1 = 0;
            targetN2 = 1;
        }

        // Eğer Nöronün beklenen değeri 1 ve hesaplanan sonucu diğer nöronunkinden daha büyükse ağırlıkları değiştirilmeyecek.
        // Aksi taktirde ağırlıklar öğrenm katsayısına göre değiştirelecek.
        Boolean işlem;

        if (outputN1 > outputN2 && targetN1 > targetN2)
        {
            işlem = true;
        }
        else if (outputN1 < outputN2 && targetN2 > targetN1)
        {
            işlem = true;
        }
        else
        {
            işlem = false;
        }

        if (işlem == false)
        {
            int count1 = 0;
            if (outputN1 > outputN2)
            {
                for (int i = 0; i < input.GetLength(0); i++)
                {
                    for (int j = 0; j < input.GetLength(1); j++)
                    {
                        N1.weights[count1] -= learningRate * input[i, j];

                        N2.weights[count1] += learningRate * input[i, j];
                        count1++;
                    }
                }
            }
            else if (outputN1 < outputN2)
            {
                for (int i = 0; i < input.GetLength(0); i++)
                {
                    for (int j = 0; j < input.GetLength(1); j++)
                    {
                        N2.weights[count1] -= learningRate * input[i, j];
                        N1.weights[count1] += learningRate * input[i, j];
                        count1++;
                    }
                }
            }
        }
    }

    public void
        TrainNetwork(List<double[,]> ones, List<double[,]> twos,
            int epochs) // Öğrenme methodunu istenen tekrar kadar çalıştırılmasını ve inputları atayan method. 
    {
        for (int epoch = 0; epoch < epochs; epoch++)
        {
            for (int i = 0;
                 i < ones.Count;
                 i++) // 1 i temsil eden matrisler öğrenme methoduna gönderiliyor bu sebeple target 1 olarak belirleniyor.
            {
                Learn(ones[i], 1);
            }

            for (int i = 0;
                 i < twos.Count;
                 i++) // 2 yi temsil eden matrisler öğrenme methoduna gönderiliyor bu sebeple target 2 olarak belirleniyor.
            {
                Learn(twos[i], 2);
            }
        }
    }

    public double TestAccuracy(List<double[,]> ones, List<double[,]> twos) // Çıkan değerlerin test edilmesi
    {
        int correctCount = 0;
        int totalCount = ones.Count + twos.Count;

        // '1' sınıfı için test
        for (int i = 0; i < ones.Count; i++)
        {
            double[,] input = ones[i];
            setİnputs(input); // Girişleri ayarlıyoruz
            var (outputN1, outputN2) = Calculate();
            int predictedClass = outputN1 > outputN2 ? 1 : 2;

            if (predictedClass == 1)
            {
                correctCount++;
                Console.WriteLine("Hedef Değer: {0} , Tahminlediği Değer: {1}", 1, 1);
            }
            else
            {
                Console.WriteLine("Hedef Değer: {0} , Tahminlediği Değer: {1}", 1, 2);
            }
        }


        // '2' sınıfı için test
        for (int i = 0; i < twos.Count; i++)
        {
            double[,] input = twos[i];
            setİnputs(input); // Girişleri ayarlıyoruz
            var (outputN1, outputN2) = Calculate();
            int predictedClass = outputN1 > outputN2 ? 1 : 2;
            if (predictedClass == 2)
            {
                correctCount++;
                Console.WriteLine("Hedef Değer: {0} , Tahminlediği Değer: {1}", 2, 2);
            }
            else
            {
                Console.WriteLine("Hedef Değer: {0} , Tahminlediği Değer: {1}", 2, 1);
            }
        }

        return (double)correctCount / totalCount;
    }

    public void
        randomMatrcicesForCalculate(double[,] input,
            int target) // Eğitim işlemine sokulmadan gönderilen matrislerin hangi sayıyı temsil ettiğini bulan method
    {
        setİnputs(input);
        var (outputN1, outputN2) = Calculate();

        int targetN1 = 0;
        int targetN2 = 0;
        if (target == 1)
        {
            targetN1 = 1;
            targetN2 = 0;
        }
        else if (target == 2)
        {
            targetN1 = 0;
            targetN2 = 1;
        }

        if (outputN1 > outputN2 && targetN1 == 1)
        {
            Console.WriteLine("Gönderdiğiniz sayı: 1");
        }
        else if (outputN1 < outputN2 && targetN2 == 1)
        {
            Console.WriteLine("Gönderdiğiniz sayı: 2");
        }
    }

}

public class Program
{
    static void Main(string[] args)
    {
        List<double[,]>
            listOfArraysForOne =
                new List<double[,]>(); // 1 i temsil eden matrislerin tutulması için bir tane liste oluşturulması.
        List<double[,]>
            listOfArraysForTwo =
                new List<double[,]>(); // 2 yi temsil eden matrislerin tutulması için bir tane liste oluşturulması.
        //List<double[,]> listOfArraysForRandoms = new List<double[,]>();

        // 1 i temsil eden matrisler
        double[,] birTemsili1 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 }
        };
        listOfArraysForOne.Add(birTemsili1);
        double[,] birTemsili2 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 }
        };
        listOfArraysForOne.Add(birTemsili2);
        double[,] birTemsili3 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 1, 0 }
        };
        listOfArraysForOne.Add(birTemsili3);
        double[,] birTemsili4 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 1, 0 }
        };
        listOfArraysForOne.Add(birTemsili4);
        double[,] birTemsili5 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 0, 1, 0, 0 }
        };
        listOfArraysForOne.Add(birTemsili5);
        double[,] birTemsili6 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 1, 0, 0 }
        };
        listOfArraysForOne.Add(birTemsili6);
        double[,] birTemsili7 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 0, 1, 1, 0 }
        };
        listOfArraysForOne.Add(birTemsili7);
        double[,] birTemsili8 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 0, 1, 0, 1 }
        };
        listOfArraysForOne.Add(birTemsili8);
        double[,] birTemsili9 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 1, 1, 0 }
        };
        listOfArraysForOne.Add(birTemsili9);
        double[,] birTemsili10 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 1, 1, 1 }
        };
        listOfArraysForOne.Add(birTemsili10);

        // 2 yi temsil eden matrisler 
        double[,] ikiTemsili1 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 1, 1, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili1);
        double[,] ikiTemsili2 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 1, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili2);
        double[,] ikiTemsili3 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 0, 1, 1, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili3);
        double[,] ikiTemsili4 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 0, 1, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili4);
        double[,] ikiTemsili5 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 1, 0, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili5);
        double[,] ikiTemsili6 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 1, 1, 0 }
        };
        listOfArraysForTwo.Add(ikiTemsili6);
        double[,] ikiTemsili7 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 1, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili7);
        double[,] ikiTemsili8 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 0, 0, 1, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili8);
        double[,] ikiTemsili9 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 0, 0, 0, 1 }
        };
        listOfArraysForTwo.Add(ikiTemsili9);
        double[,] ikiTemsili10 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 1, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 0, 0, 0 }
        };
        listOfArraysForTwo.Add(ikiTemsili10);


        double learningRate = 0.03;
        int epochs = 40;

        NeuralNetwork neuralNetwork = new NeuralNetwork(learningRate); // N1 ve N2 nin oluşturulması.

        neuralNetwork.TrainNetwork(listOfArraysForOne, listOfArraysForTwo, epochs); // Öğrenme işleminin yapılması

        double accuracy =
            neuralNetwork.TestAccuracy(listOfArraysForOne,
                listOfArraysForTwo); // Öğrenme işleminin test edilip doğruluk değerinin atanması
        Console.WriteLine($"Doğruluk: {accuracy * 100}%"); // doğruluk değerinin ekrana bastırılması. 

        double[,] random1 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 1, 1 }
        };
        neuralNetwork.randomMatrcicesForCalculate(random1, 1);

        double[,] random2 = new double[,]
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 1, 1 }
        };
        neuralNetwork.randomMatrcicesForCalculate(random2, 1);

        double[,] random3 = new double[,]
        {
            { 0, 1, 1, 1, 0 },
            { 1, 0, 0, 0, 1 },
            { 0, 0, 0, 0, 0 },
            { 0, 0, 1, 0, 0 },
            { 1, 1, 1, 1, 1 }
        };
        neuralNetwork.randomMatrcicesForCalculate(random3, 2);
    }
}