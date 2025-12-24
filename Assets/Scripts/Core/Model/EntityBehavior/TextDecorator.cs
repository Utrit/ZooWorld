using Core.Structs;
using MessagePipe;

namespace Core.Model.EntityBehavior
{
    public class TextDecorator : IInteractionDecorator
    {
        private string _text;
        private float _time;
        private IPublisher<InWorldTextMessage> _publisher;
        private ITransform _transform;

        public TextDecorator(string text, float time, IPublisher<InWorldTextMessage> publisher, ITransform transform)
        {
            _text = text;
            _time = time;
            _publisher = publisher;
            _transform = transform;
        }

        public void Decorate()
        {
            _publisher.Publish(new InWorldTextMessage { Text = _text, Position = _transform.Position, Time = _time });
        }
    }
}