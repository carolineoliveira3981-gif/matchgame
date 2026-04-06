using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace matchgame
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetUpGame();
        }

        private void SetUpGame()
        {  
            List<string> animalEmoji = new List<string>()
            {
                "🐶", "🐶",
                "🐱", "🐱",
                "🐭", "🐭",
                "🐹", "🐹",
                "🐰", "🐰",
                "🦊", "🦊",
                "🐻", "🐻",
                "🐼", "🐼",
                "🕷️", "🕷️",
                "🦋", "🦋",
            };
            
            Random random = new Random(); // cria um novo gerador de números aleatórios
            //localiza cada textblock dentro do mainGrid e atribui um emoji aleatório a cada um, removendo o emoji da lista para evitar repetições:
            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>()) // repete as declarações seguintes para cada um
            {
                int index = random.Next(animalEmoji.Count); // escolhe um número aleatório entre 0 e o número do emoji que ficou na lista, e o chama de "index"
                string nextEmoji = animalEmoji[index]; // usa o número aleatório chamado "index" para obter um emoji aleatório da lista
                textBlock.Text = nextEmoji; //atualiza o textblock com o emoji aleatório da lista
                animalEmoji.RemoveAt(index); //remove o emoji aleatório da lista para evitar que ele seja usado novamente
            }

        }
    }
}