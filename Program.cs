using System;
using System.Collections.Generic;
using AtividadePraticaFinal.Models;

namespace AtividadePraticaFinal
{
    internal class Program
    {
        static List<Student> studentsList = new List<Student>();
        static List<Course> coursesList = new List<Course>();
        static List<Enrollment> enrollmentsList = new List<Enrollment>();

        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("=== PLATAFORMA DE CURSOS ===");
                Console.WriteLine("1 - Cadastrar Novo Aluno");
                Console.WriteLine("2 - Consultar Alunos Cadastrados");
                Console.WriteLine("3 - Cadastrar Novo Curso");
                Console.WriteLine("4 - Matricular Aluno em um Curso");
                Console.WriteLine("5 - Verificar / Atualizar Progresso");
                Console.WriteLine("6 - Remover Aluno");
                Console.WriteLine("7 - Remover Curso");
                Console.WriteLine("8 - Sair");
                Console.Write("\nEscolha uma opção: ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        RegisterStudent();
                        break;
                    case "2":
                        ListStudents();
                        break;
                    case "3":
                        RegisterCourse();
                        break;
                    case "4":
                        EnrollStudent();
                        break;
                    case "5":
                        CheckProgress();
                        break;
                    case "6":
                        RemoveStudent();
                        break;
                    case "7":
                        RemoveCourse();
                        break;
                    case "8":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Pressione ENTER para tentar novamente.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // ==========================================
        // 1. CADASTRAR ALUNO
        // ==========================================
        static void RegisterStudent()
        {
            Console.Clear();
            Console.WriteLine("--- CADASTRAR ALUNO ---");

            Student newStudent = new Student();

            Console.Write("Nome do aluno: ");
            newStudent.name = Console.ReadLine();

            Console.Write("CPF do aluno: ");
            newStudent.cpf = Console.ReadLine();

            studentsList.Add(newStudent);

            Console.WriteLine("\nAluno cadastrado com sucesso!");
            Console.WriteLine("Pressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }

        // ==========================================
        // 2. CONSULTAR ALUNOS CADASTRADOS
        // ==========================================
        static void ListStudents()
        {
            Console.Clear();
            Console.WriteLine("--- ALUNOS CADASTRADOS ---");

            if (studentsList.Count == 0)
            {
                Console.WriteLine("Nenhum aluno cadastrado no sistema.");
            }
            else
            {
                foreach (var student in studentsList)
                {
                    Console.WriteLine($"\nNome: {student.name} | CPF: {student.cpf}");

                    // Busca todas as matrículas ligadas a este aluno
                    var studentEnrollments = enrollmentsList.FindAll(e => e.student == student);

                    if (studentEnrollments.Count > 0)
                    {
                        Console.WriteLine("   Cursos matriculados:");
                        foreach (var env in studentEnrollments)
                        {
                            Console.WriteLine($"   -> {env.course.name} ({env.CalculateProgress():F1}% concluído)");
                        }
                    }
                    else
                    {
                        Console.WriteLine("   -> Nenhuma matrícula ativa no momento.");
                    }
                    Console.WriteLine("--------------------------------------------------");
                }
            }

            Console.WriteLine("\nPressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }

        // ==========================================
        // 3. CADASTRAR CURSO
        // ==========================================
        static void RegisterCourse()
        {
            Console.Clear();
            Console.WriteLine("--- CADASTRAR CURSO ---");
            Console.WriteLine("1 - Curso Gratuito");
            Console.WriteLine("2 - Curso Pago");
            Console.Write("Tipo de curso: ");
            string type = Console.ReadLine();

            Console.Write("Nome do curso: ");
            string name = Console.ReadLine();

            Console.Write("Total de aulas do curso: ");
            int lessons = Convert.ToInt32(Console.ReadLine());

            if (type == "1")
            {
                FreeCourse freeCourse = new FreeCourse();
                freeCourse.id = coursesList.Count + 1;
                freeCourse.name = name;
                freeCourse.totalLessons = lessons;

                coursesList.Add(freeCourse);
                Console.WriteLine("\nCurso Gratuito cadastrado com sucesso!");
            }
            else if (type == "2")
            {
                PaidCourse paidCourse = new PaidCourse();
                paidCourse.id = coursesList.Count + 1;
                paidCourse.name = name;
                paidCourse.totalLessons = lessons;

                Console.Write("Preço do curso (ex: 150,00): ");
                paidCourse.price = Convert.ToDecimal(Console.ReadLine());

                coursesList.Add(paidCourse);
                Console.WriteLine("\nCurso Pago cadastrado com sucesso!");
            }

            Console.WriteLine("Pressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }

        // ==========================================
        // 4. MATRICULAR ALUNO
        // ==========================================
        static void EnrollStudent()
        {
            Console.Clear();
            Console.WriteLine("--- MATRICULAR ALUNO ---");

            if (studentsList.Count == 0 || coursesList.Count == 0)
            {
                Console.WriteLine("Para matricular, é necessário ter pelo menos um aluno e um curso cadastrados.");
                Console.WriteLine("Pressione ENTER para voltar ao menu.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("\nAlunos Disponíveis:");
            for (int i = 0; i < studentsList.Count; i++)
            {
                Console.WriteLine($"[{i}] Nome: {studentsList[i].name} | CPF: {studentsList[i].cpf}");
            }
            Console.Write("\nDigite o número entre colchetes [ ] do aluno desejado: ");
            int studentIndex = Convert.ToInt32(Console.ReadLine());

            if (studentIndex < 0 || studentIndex >= studentsList.Count) return;
            Student selectedStudent = studentsList[studentIndex];

            Console.WriteLine("\nCursos Disponíveis:");
            foreach (var c in coursesList)
            {
                Console.WriteLine($"ID: {c.id} - {c.name} ({c.totalLessons} aulas)");
            }
            Console.Write("\nDigite o ID do curso desejado: ");
            int courseId = Convert.ToInt32(Console.ReadLine());

            Course selectedCourse = coursesList.Find(c => c.id == courseId);

            if (selectedCourse == null) return;

            Enrollment enrollment = new Enrollment();
            enrollment.student = selectedStudent;
            enrollment.course = selectedCourse;
            enrollment.completedLessons = 0;

            if (selectedCourse is PaidCourse paidCourse)
            {
                Console.WriteLine($"\nEste curso é pago. Valor: {paidCourse.price:C}");
                Console.WriteLine("Forma de pagamento (1 - Cartão | 2 - Pix): ");
                string payOption = Console.ReadLine();

                if (payOption == "1") enrollment.paymentMethod = new CreditCardPayment();
                else enrollment.paymentMethod = new PixPayment();

                enrollment.paymentMethod.ProcessPayment(paidCourse.price);
            }

            enrollmentsList.Add(enrollment);
            Console.WriteLine($"\nMatrícula de {selectedStudent.name} realizada com sucesso!");
            Console.WriteLine("Pressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }

        // ==========================================
        // 5. VERIFICAR / ATUALIZAR PROGRESSO
        // ==========================================
        static void CheckProgress()
        {
            Console.Clear();
            Console.WriteLine("--- PROGRESSO DOS ALUNOS ---");

            if (enrollmentsList.Count == 0)
            {
                Console.WriteLine("Nenhuma matrícula realizada ainda.");
                Console.WriteLine("Pressione ENTER para voltar ao menu.");
                Console.ReadLine();
                return;
            }

            for (int i = 0; i < enrollmentsList.Count; i++)
            {
                var env = enrollmentsList[i];
                Console.WriteLine($"[{i}] Aluno: {env.student.name} | Curso: {env.course.name} | Progresso: {env.CalculateProgress():F1}%");
            }

            Console.Write("\nDigite o número entre colchetes [ ] para atualizar (ou -1 para voltar): ");
            int index = Convert.ToInt32(Console.ReadLine());

            if (index >= 0 && index < enrollmentsList.Count)
            {
                var env = enrollmentsList[index];
                Console.Write($"\nQuantas NOVAS aulas o aluno concluiu agora? (Atual: {env.completedLessons} de {env.course.totalLessons}): ");
                int addedLessons = Convert.ToInt32(Console.ReadLine());

                if (addedLessons < 0)
                {
                    Console.WriteLine("\n[ERRO] Não é possível adicionar um número negativo de aulas.");
                }
                else if (env.completedLessons + addedLessons > env.course.totalLessons)
                {
                    Console.WriteLine($"\n[ERRO] O aluno não pode ultrapassar o limite de {env.course.totalLessons} aulas do curso.");
                }
                else
                {
                    env.completedLessons += addedLessons;
                    Console.WriteLine($"\nProgresso atualizado com sucesso para {env.CalculateProgress():F1}%!");
                }
            }

            Console.WriteLine("Pressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }

        // ==========================================
        // 6. REMOVER ALUNO
        // ==========================================
        static void RemoveStudent()
        {
            Console.Clear();
            Console.WriteLine("--- REMOVER ALUNO ---");

            if (studentsList.Count == 0)
            {
                Console.WriteLine("Nenhum aluno cadastrado.");
                Console.WriteLine("Pressione ENTER para voltar ao menu.");
                Console.ReadLine();
                return;
            }

            for (int i = 0; i < studentsList.Count; i++)
            {
                Console.WriteLine($"[{i}] Nome: {studentsList[i].name} | CPF: {studentsList[i].cpf}");
            }

            Console.Write("\nDigite o número [ ] do aluno que deseja remover (ou -1 para cancelar): ");
            int index = Convert.ToInt32(Console.ReadLine());

            if (index >= 0 && index < studentsList.Count)
            {
                Student studentToRemove = studentsList[index];

                enrollmentsList.RemoveAll(e => e.student == studentToRemove);
                studentsList.RemoveAt(index);

                Console.WriteLine($"\nAluno '{studentToRemove.name}' e suas matrículas foram removidos!");
            }

            Console.WriteLine("Pressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }

        // ==========================================
        // 7. REMOVER CURSO
        // ==========================================
        static void RemoveCourse()
        {
            Console.Clear();
            Console.WriteLine("--- REMOVER CURSO ---");

            if (coursesList.Count == 0)
            {
                Console.WriteLine("Nenhum curso cadastrado.");
                Console.WriteLine("Pressione ENTER para voltar ao menu.");
                Console.ReadLine();
                return;
            }

            for (int i = 0; i < coursesList.Count; i++)
            {
                Console.WriteLine($"[{i}] ID: {coursesList[i].id} - {coursesList[i].name}");
            }

            Console.Write("\nDigite o número [ ] do curso que deseja remover (ou -1 para cancelar): ");
            int index = Convert.ToInt32(Console.ReadLine());

            if (index >= 0 && index < coursesList.Count)
            {
                Course courseToRemove = coursesList[index];

                enrollmentsList.RemoveAll(e => e.course == courseToRemove);
                coursesList.RemoveAt(index);

                Console.WriteLine($"\nCurso '{courseToRemove.name}' e matrículas associadas foram removidos!");
            }

            Console.WriteLine("Pressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }
    }
}