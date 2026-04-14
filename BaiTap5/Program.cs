// Bài Tập Buổi 5


//Bài 1: Kiểm tra số chẵn/lẻ
Console.Write(" Nhap so nguyen muon kiem tra : ");
int n1 = int.Parse(Console.ReadLine());
if (n1 % 2 == 0)
    Console.WriteLine("So chan");
else
    Console.WriteLine("So le");

// Bài 2: So sánh 2 số
Console.WriteLine(" Nhap lan luot hai so muon so sanh ");
Console.Write(" Nhap a: ");
double a = double.Parse(Console.ReadLine());
Console.Write("Nhap b: ");
double b = double.Parse(Console.ReadLine());
if (a > b)
    Console.WriteLine("a lon hon");
else if (a < b)
    Console.WriteLine("b lon hon");
else
    Console.WriteLine("Hai so bang nhau");

// Bai 3 Kiểm tra số dương / âm / 0
Console.Write(" Nhap so muon kiem tra: ");
double n2 = double.Parse(Console.ReadLine());
if (n2 > 0)
    Console.WriteLine("So duong");
else if (n2 < 0)
    Console.WriteLine("So am");
else
    Console.WriteLine("So 0");

// Bài 4: Kiểm tra tuổi
Console.WriteLine("=== Kiem tra tuoi === ");
Console.Write("Nhap tuoi muon kiem tra : ");
int age = int.Parse(Console.ReadLine());
if (age < 18)
    Console.WriteLine("Chua du tuoi");
else
    Console.WriteLine("Da du tuoi");

//Bài 5: Xếp loại học lực
Console.WriteLine("=== Xep loai hoc luc === ");
Console.Write("Nhap diem: ");
double diem = double.Parse(Console.ReadLine());
if (diem >= 8)
    Console.WriteLine("Gioi");
else if (diem >= 6.5)
    Console.WriteLine("Kha");
else if (diem >= 5)
    Console.WriteLine("Trung binh");
else
    Console.WriteLine("Yeu");

// Bài 6: Tính tiền điện đơn giản
Console.WriteLine("=== Tinh tien dien ===");
Console.Write("Nhap so dien (kwh) : ");
int kwh = int.Parse(Console.ReadLine());
int tien ;
if (kwh <= 50)
{
    tien = kwh * 1500;
    Console.WriteLine($"So tien dien phai dong la : {tien:N0} VND");
}
else
{
    tien = kwh * 2000;
    Console.WriteLine($"So tien dien phai dong la : {tien:N0} VND");
}

// Bài 7: Kiểm tra năm nhuận
Console.WriteLine("=== Kiem tra nam nhuan ===");
Console.Write("Nhap so nam muon kiem tra : ");
int year = int.Parse(Console.ReadLine());
if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
{
    Console.WriteLine($"Vay nam {year} la nam nhuan ");
}
else
{
    Console.WriteLine($"Vay nam {year} khong phai nam nhuan ");
}

// Bài 8: Ngày trong tuần
Console.WriteLine("=== Ngay trong tuan ===");
Console.Write("Nhap so (1-7) : ");
int number=int.Parse(Console.ReadLine());
switch (number)
{
    case 1: Console.WriteLine("Thu 2 "); break;
    case 2: Console.WriteLine("Thu 3 "); break;
    case 3: Console.WriteLine("Thu 4 "); break;
    case 4: Console.WriteLine("Thu 5 "); break;
    case 5: Console.WriteLine("Thu 6 "); break;
    case 6: Console.WriteLine("Thu 7 "); break;
    case 7: Console.WriteLine("Chu nhat "); break;
    default: Console.WriteLine("Khong hop le"); break;
}

// Bài 9: Menu đơn giản
Console.WriteLine("===  MENU  ===");
Console.WriteLine("1. Xem thong tin ");
Console.WriteLine("2. Cai dat ");
Console.WriteLine("3. Thoat ");
Console.Write("Chon so :  ");
int chon=int.Parse(Console.ReadLine());
switch (chon)
{
    case 1:Console.WriteLine("Ban chon xem thong tin"); break;
    case 2:Console.WriteLine("Ban chon cai dat"); break;
    case 3:Console.WriteLine("Ban chon thoat"); break;
    default: Console.WriteLine("Lua chon khong hop le"); break;
    
}

//Bài 10: Giải phương trình bậc 1
Console.WriteLine("Gia phuong trinh cx + d = 0");
Console.Write("Nhap c : ");
double c=double.Parse(Console.ReadLine());
Console.Write("Nhap d : ");
double d  =double.Parse(Console.ReadLine());
if (c == 0 && d == 0)
{
    Console.WriteLine("Phuong trinh co vo so nghiem");
}
else if (c == 0 && d != 0)
{
    Console.WriteLine("Phuong trinh vo nghiem");
}
else
{
    double x = -d / c;
    Console.WriteLine($"Nghiem x = {x}");
}

// Bài 11: Tính BMI
Console.WriteLine("=== Tinh BMI ===");
Console.Write("Nhap so chieu cao (m) : ");
double height = double.Parse(Console.ReadLine());
Console.Write("Nhap so can nang (kg) : ");
double weihght = double.Parse(Console.ReadLine());
double bmi= weihght / (height * height);
Console.WriteLine($"BMI = {bmi:F2}");
if (bmi < 18.5)
{
    Console.WriteLine("Gay");
}
else if (bmi < 25)
{
    Console.WriteLine("Binh thuong");
}
else if (bmi < 30)
{
    Console.WriteLine("Thua can");
}
else
{
    Console.WriteLine("Beo phi");
}