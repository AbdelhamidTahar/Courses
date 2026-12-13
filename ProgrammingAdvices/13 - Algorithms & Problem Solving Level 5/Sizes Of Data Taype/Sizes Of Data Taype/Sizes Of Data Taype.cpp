#include <iostream>
#include <iomanip>
#include <string>
#include <vector>
#include <cstdint>

using namespace std;

void PrintType(const string& name, size_t size)
{
    cout << left
        << setw(25) << name
        << setw(10) << size
        << (size * 8) << " byts"
        << '\n';
}

int main()
{
    cout << "=========================================\n";
    cout << "        C++ DATA TYPES SIZE REPORT\n";
    cout << "=========================================\n\n";

    cout << "Platform:\n";
    cout << "Pointer Size = " << sizeof(void*) << " bytes\n";

    if (sizeof(void*) == 8)
        cout << "Architecture = 64-bit\n";
    else if (sizeof(void*) == 4)
        cout << "Architecture = 32-bit\n";
    else
        cout << "Architecture = Unknown\n";

    cout << "\n";

    cout << left
        << setw(25) << "Type"
        << setw(10) << "Bytes"
        << "Byts\n";

    cout << string(45, '=') << '\n';

    PrintType("bool", sizeof(bool));

    PrintType("char", sizeof(char));
    PrintType("signed char", sizeof(signed char));
    PrintType("unsigned char", sizeof(unsigned char));

    PrintType("wchar_t", sizeof(wchar_t));
    PrintType("char8_t", sizeof(char8_t));
    PrintType("char16_t", sizeof(char16_t));
    PrintType("char32_t", sizeof(char32_t));

    PrintType("short", sizeof(short));
    PrintType("unsigned short", sizeof(unsigned short));

    PrintType("int", sizeof(int));
    PrintType("unsigned int", sizeof(unsigned int));

    PrintType("long", sizeof(long));
    PrintType("unsigned long", sizeof(unsigned long));

    PrintType("long long", sizeof(long long));
    PrintType("unsigned long long",
        sizeof(unsigned long long));

    PrintType("float", sizeof(float));
    PrintType("double", sizeof(double));
    PrintType("long double", sizeof(long double));

    cout << "\n";
    cout << "------------ POINTERS ------------\n";

    PrintType("int*", sizeof(int*));
    PrintType("double*", sizeof(double*));
    PrintType("char*", sizeof(char*));
    PrintType("bool*", sizeof(bool*));
    PrintType("void*", sizeof(void*));
    PrintType("string*", sizeof(string*));

    cout << "\n";
    cout << "-------- FIXED WIDTH TYPES --------\n";

    PrintType("int8_t", sizeof(int8_t));
    PrintType("uint8_t", sizeof(uint8_t));

    PrintType("int16_t", sizeof(int16_t));
    PrintType("uint16_t", sizeof(uint16_t));

    PrintType("int32_t", sizeof(int32_t));
    PrintType("uint32_t", sizeof(uint32_t));

    PrintType("int64_t", sizeof(int64_t));
    PrintType("uint64_t", sizeof(uint64_t));

    cout << "\n";
    cout << "------ STANDARD LIBRARY TYPES ------\n";

    PrintType("std::string", sizeof(string));
    PrintType("std::vector<int>",
        sizeof(vector<int>));

    cout << "\n=========================================\n";
}