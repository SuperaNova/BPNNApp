using Backprop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BPNNApp
{
    public partial class Form1 : Form
    {
        NeuralNet nn;
        public const int INPUT_NEURONS = 4;        // Changed from 2 to 4 for 4-input AND gate
        public const int HIDDEN_LAYERS = 1;        // Starting with 8 hidden neurons (experiment to find minimum)
        public const int OUTPUT_NEURONS = 1;
        public const int EPOCHS = 1200;             // Starting with 500 epochs (experiment to find minimum)
        
        // Accuracy thresholds - much more stringent!
        private const double STRICT_THRESHOLD = 0.1;    // Very strict: output must be within 0.1 of target
        private const double MODERATE_THRESHOLD = 0.2;  // Moderate: output must be within 0.2 of target
        private const double LENIENT_THRESHOLD = 0.5;   // Lenient: original threshold
        
        // Metrics tracking
        private int totalEpochs = 0;               // Cumulative epochs across all training sessions
        private int currentHiddenNeurons = 0;
        private double strictAccuracy = 0;
        private double moderateAccuracy = 0;
        private double averageError = 0;
        private string currentStatus = "Ready";
        
        public Form1()
        {
            InitializeComponent();
            UpdateMetricsDisplay();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (nn == null)
            {
                UpdateStatus("Please create BPNN first!");
                return;
            }
            
            UpdateStatus("Training...");
            Application.DoEvents();
            
            TrainAndGate();
            
            totalEpochs += EPOCHS;  // Add current training epochs to total
            CalculateAllAccuracyMetrics();
            
            UpdateStatus($"Training completed! Total Epochs: {totalEpochs}, Strict Accuracy: {strictAccuracy:F1}%");
            UpdateMetricsDisplay();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            nn = new NeuralNet(INPUT_NEURONS, HIDDEN_LAYERS, OUTPUT_NEURONS);
            currentHiddenNeurons = HIDDEN_LAYERS;
            totalEpochs = 0;  // Reset total epochs when creating new network
            strictAccuracy = 0;
            moderateAccuracy = 0;
            averageError = 0;
            
            UpdateStatus("Neural network created successfully!");
            UpdateMetricsDisplay();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (nn == null)
            {
                UpdateStatus("Please create and train BPNN first!");
                return;
            }
            
            try
            {
                // Test the trained network
                nn.setInputs(0, Convert.ToDouble(textBox1.Text));
                nn.setInputs(1, Convert.ToDouble(textBox2.Text));
                nn.setInputs(2, Convert.ToDouble(textBox3.Text));
                nn.setInputs(3, Convert.ToDouble(textBox4.Text));
                nn.run();
                
                double output = nn.getOuputData(0);
                textBox5.Text = output.ToString("F4");
                
                // Determine if this is correct for AND gate
                double input1 = Convert.ToDouble(textBox1.Text);
                double input2 = Convert.ToDouble(textBox2.Text);
                double input3 = Convert.ToDouble(textBox3.Text);
                double input4 = Convert.ToDouble(textBox4.Text);
                
                double expectedOutput = (input1 == 1.0 && input2 == 1.0 && input3 == 1.0 && input4 == 1.0) ? 1.0 : 0.0;
                double error = Math.Abs(expectedOutput - output);
                
                // Multi-level accuracy assessment
                bool strictCorrect = error <= STRICT_THRESHOLD;
                bool moderateCorrect = error <= MODERATE_THRESHOLD;
                bool lenientCorrect = error <= LENIENT_THRESHOLD;
                
                string accuracy = strictCorrect ? "Excellent" : moderateCorrect ? "Good" : lenientCorrect ? "Poor" : "Failed";
                string result = strictCorrect ? "✓✓ Excellent" : moderateCorrect ? "✓ Good" : lenientCorrect ? "~ Poor" : "✗ Failed";
                
                UpdateStatus($"Test: {result} (Expected: {expectedOutput}, Got: {output:F4}, Error: {error:F4}, Quality: {accuracy})");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error during test: {ex.Message}");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (nn == null)
            {
                UpdateStatus("Please create and train BPNN first!");
                return;
            }
            
            string results = TestAllCombinations();
            MessageBox.Show(results, "All Input Combinations Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            CalculateAllAccuracyMetrics();
            UpdateStatus($"All combinations tested. Strict: {strictAccuracy:F1}%, Total Epochs: {totalEpochs}");
            UpdateMetricsDisplay();
        }

        /// <summary>
        /// Train the 4-input AND gate with all 16 possible combinations
        /// </summary>
        private void TrainAndGate()
        {
            // For AND gate: output is 1 only when ALL inputs are 1, otherwise 0
            for(int x = 0; x < EPOCHS; x++)
            {
                // Training set 1: 0000 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 2: 0001 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 3: 0010 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 4: 0011 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 5: 0100 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 6: 0101 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 7: 0110 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 8: 0111 -> 0
                nn.setInputs(0, 0.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 9: 1000 -> 0
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 10: 1001 -> 0
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 11: 1010 -> 0
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 12: 1011 -> 0
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 0.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 13: 1100 -> 0
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 14: 1101 -> 0
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 0.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 15: 1110 -> 0
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // Training set 16: 1111 -> 1 (Only this combination outputs 1 for AND gate)
                nn.setInputs(0, 1.0);
                nn.setInputs(1, 1.0);
                nn.setInputs(2, 1.0);
                nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 1.0);
                nn.learn();
            }
        }

        private string TestAllCombinations()
        {
            StringBuilder results = new StringBuilder();
            results.AppendLine("4-Input AND Gate Test Results (Enhanced Accuracy Assessment):");
            results.AppendLine("Input1 Input2 Input3 Input4 | Expected | Actual | Error  | Quality");
            results.AppendLine("-------|-------|-------|-------|----------|--------|--------|----------");
            
            int strictCount = 0, moderateCount = 0, lenientCount = 0;
            double totalError = 0;
            
            // Test all 16 combinations
            for (int i = 0; i < 16; i++)
            {
                // Convert i to binary inputs
                double input1 = (i & 8) > 0 ? 1.0 : 0.0;  // bit 3
                double input2 = (i & 4) > 0 ? 1.0 : 0.0;  // bit 2
                double input3 = (i & 2) > 0 ? 1.0 : 0.0;  // bit 1
                double input4 = (i & 1) > 0 ? 1.0 : 0.0;  // bit 0
                
                nn.setInputs(0, input1);
                nn.setInputs(1, input2);
                nn.setInputs(2, input3);
                nn.setInputs(3, input4);
                nn.run();
                
                double output = nn.getOuputData(0);
                double expectedOutput = (input1 == 1.0 && input2 == 1.0 && input3 == 1.0 && input4 == 1.0) ? 1.0 : 0.0;
                double error = Math.Abs(expectedOutput - output);
                totalError += error;
                
                // Multi-level accuracy assessment
                bool strictCorrect = error <= STRICT_THRESHOLD;
                bool moderateCorrect = error <= MODERATE_THRESHOLD;
                bool lenientCorrect = error <= LENIENT_THRESHOLD;
                
                if (strictCorrect) strictCount++;
                if (moderateCorrect) moderateCount++;
                if (lenientCorrect) lenientCount++;
                
                string quality = strictCorrect ? "Excellent" : moderateCorrect ? "Good" : lenientCorrect ? "Poor" : "Failed";
                string symbol = strictCorrect ? "✓✓" : moderateCorrect ? "✓ " : lenientCorrect ? "~ " : "✗ ";
                
                results.AppendLine($"   {input1}      {input2}      {input3}      {input4}   |    {expectedOutput}     | {output:F3}  | {error:F3}  | {symbol}{quality}");
            }
            
            results.AppendLine();
            results.AppendLine("=== ACCURACY SUMMARY ===");
            results.AppendLine($"Strict Accuracy  (≤{STRICT_THRESHOLD:F1} error): {strictCount}/16 ({(strictCount * 100.0 / 16):F1}%)");
            results.AppendLine($"Moderate Accuracy(≤{MODERATE_THRESHOLD:F1} error): {moderateCount}/16 ({(moderateCount * 100.0 / 16):F1}%)");
            results.AppendLine($"Lenient Accuracy (≤{LENIENT_THRESHOLD:F1} error): {lenientCount}/16 ({(lenientCount * 100.0 / 16):F1}%)");
            results.AppendLine($"Average Error: {(totalError / 16):F4}");
            results.AppendLine();
            results.AppendLine("=== TRAINING PARAMETERS ===");
            results.AppendLine($"- Hidden Neurons: {currentHiddenNeurons}");
            results.AppendLine($"- Total Epochs: {totalEpochs}");
            results.AppendLine();
            results.AppendLine("=== QUALITY INTERPRETATION ===");
            results.AppendLine("✓✓ Excellent: Error ≤ 0.1 (High precision)");
            results.AppendLine("✓  Good:      Error ≤ 0.2 (Acceptable)");
            results.AppendLine("~  Poor:      Error ≤ 0.5 (Barely acceptable)");
            results.AppendLine("✗  Failed:    Error > 0.5 (Unacceptable)");
            
            return results.ToString();
        }

        private void CalculateAllAccuracyMetrics()
        {
            if (nn == null) 
            {
                strictAccuracy = moderateAccuracy = averageError = 0.0;
                return;
            }
            
            int strictCount = 0, moderateCount = 0, lenientCount = 0;
            double totalError = 0;
            
            // Test all 16 combinations
            for (int i = 0; i < 16; i++)
            {
                double in1 = (i & 8) > 0 ? 1.0 : 0.0;
                double in2 = (i & 4) > 0 ? 1.0 : 0.0;
                double in3 = (i & 2) > 0 ? 1.0 : 0.0;
                double in4 = (i & 1) > 0 ? 1.0 : 0.0;
                
                nn.setInputs(0, in1);
                nn.setInputs(1, in2);
                nn.setInputs(2, in3);
                nn.setInputs(3, in4);
                nn.run();
                
                double out1 = nn.getOuputData(0);
                double expected = (in1 == 1.0 && in2 == 1.0 && in3 == 1.0 && in4 == 1.0) ? 1.0 : 0.0;
                double err = Math.Abs(expected - out1);
                totalError += err;
                
                if (err <= STRICT_THRESHOLD) strictCount++;
                if (err <= MODERATE_THRESHOLD) moderateCount++;
                if (err <= LENIENT_THRESHOLD) lenientCount++;
            }
            
            strictAccuracy = (strictCount * 100.0 / 16);
            moderateAccuracy = (moderateCount * 100.0 / 16);
            averageError = (totalError / 16);
        }

        private void UpdateMetricsDisplay()
        {
            lblEpochs.Text = $"Total Epochs: {totalEpochs}";
            lblHiddenNeurons.Text = $"Hidden Neurons: {currentHiddenNeurons}";
            lblStatus.Text = $"Status: {currentStatus}";
        }

        private void UpdateStatus(string status)
        {
            currentStatus = status;
            lblStatus.Text = $"Status: {currentStatus}";
            Application.DoEvents();
        }
        private void TestConfiguration(int hiddenNeurons, int epochs)
        {
            // Create network with specified parameters
            nn = new NeuralNet(INPUT_NEURONS, hiddenNeurons, OUTPUT_NEURONS);
            
            UpdateStatus($"Testing config: {hiddenNeurons} hidden neurons, {epochs} epochs");
            
            // Train with specified epochs
            for(int x = 0; x < epochs; x++)
            {
                TrainSingleEpoch();
            }
            
            totalEpochs += epochs;  // Add to total epochs
            currentHiddenNeurons = hiddenNeurons;
            CalculateAllAccuracyMetrics();
            
            UpdateStatus($"Config tested. Total Epochs: {totalEpochs}, Strict Accuracy: {strictAccuracy:F1}%");
            UpdateMetricsDisplay();
        }
        private void TrainSingleEpoch()
        {
            // All 16 training combinations for 4-input AND gate
            for (int i = 0; i < 16; i++)
            {
                double input1 = (i & 8) > 0 ? 1.0 : 0.0;
                double input2 = (i & 4) > 0 ? 1.0 : 0.0;
                double input3 = (i & 2) > 0 ? 1.0 : 0.0;
                double input4 = (i & 1) > 0 ? 1.0 : 0.0;
                double expectedOutput = (input1 == 1.0 && input2 == 1.0 && input3 == 1.0 && input4 == 1.0) ? 1.0 : 0.0;
                
                nn.setInputs(0, input1);
                nn.setInputs(1, input2);
                nn.setInputs(2, input3);
                nn.setInputs(3, input4);
                nn.setDesiredOutput(0, expectedOutput);
                nn.learn();
            }
        }
    }
}
