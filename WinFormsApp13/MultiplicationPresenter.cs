using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp13
{
    public class MultiplicationPresenter
    {
        private IMultiplicationView view;
        private MultiplicationModel model;

        public MultiplicationPresenter(IMultiplicationView view, MultiplicationModel model)
        {
            this.view = view;
            this.model = model;

            this.view.NewExampleRequested += OnNewExampleRequested;
        }

        private void OnNewExampleRequested(object sender, EventArgs e)
        {
            model.GenerateNew();
            view.ShowExample(model.First, model.Second, model.Result);
        }
    }
}
