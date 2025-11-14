using System;
using System.Text;
using AlvaroPerez.MergeFactories.Utils;

namespace AlvaroPerez.MergeFactories.Model
{
    public class ComponentSerializationHelper
    {
        public static class Serialization
        {
            public const string ClassIndexDelimiter = "_";
            public const string ComponentSeparator = "-";
            public const string ComponentsStart = "(";
            public const string ComponentsEnd = ")";
        }

        private ItemClass.Level level;

        public ComponentSerializationHelper(ItemClass.Level level)
        {
            this.level = level;
        }
        
        public string Serialize(IItemComponent component)
        {
            var sb = new StringBuilder();

            int classIndex = -1;
            for (var i = 0; i < level.componentClasses.Count; i++)
            {
                var componentClass = level.componentClasses[i];
                if (componentClass == component.ComponentClass)
                {
                    classIndex = i;
                    break;
                }
            }
            if (classIndex < 0)
            {
                throw new InvalidOperationException("component class not found");
            }

            sb.Append(classIndex.ToString());
            sb.Append(Serialization.ClassIndexDelimiter);
            sb.Append(component.Serialize());

            return sb.ToString();
        }

        public IItemComponent Deserialize(string token)
        {
            int tokenStart = 0;
            var classIndex = SerializationUtils.DeserializeInt(token, ref tokenStart,  Serialization.ClassIndexDelimiter);
            var componentToken = token.Substring(tokenStart);
            var componentClass = level.componentClasses[classIndex];
            switch (componentClass)
            {
                default:
                    throw new ArgumentOutOfRangeException($"Unknown component class {componentClass.GetType().Name}", nameof(token));
                case PassiveProducerClass passive:
                    return PassiveProducer.Deserialize(passive, componentToken);
                case ActiveProducerClass active:
                    return ActiveProducer.Deserialize(active, componentToken);
            }
        }
    }
}
