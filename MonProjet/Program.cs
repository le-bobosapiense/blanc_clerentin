	
int saisirentierpositif (string message){
	int n = 0;
	bool valide = false;

	while (valide == false){
		try {
			Console.WriteLine($"{message}");
			n = Convert.ToInt32(Console.ReadLine());
			if (n > 0)
				valide = true;
			else
				Console.WriteLine($"erreur : la valeur dois être strictement positive");
		}
		catch{
			Console.WriteLine("erreur : vous devez entrer un entier !");
		}
	}
	Console.WriteLine($"votre présision est	: {n}");
	return n;
}

double calcul (int n){
	double somme = 0;
	int signe = 1;
	for (int j = 1; j <n*2; j=j+2){
		somme = somme +signe*(1.0 /j);
		signe = -signe;
	}
	//Console.WriteLine($"somme = {somme}"); 
	return 4*somme;
}

int n = saisirentierpositif("Saisir un entier positif :");
double pi = calcul(n);
Console.WriteLine($"pi = {pi}");
