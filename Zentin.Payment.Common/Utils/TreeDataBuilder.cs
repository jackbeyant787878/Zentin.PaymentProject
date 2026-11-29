using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Zentin.Payment.Common.Utils
{
    /// <summary>
    /// [ Generic tree structure builder ]
    /// Purpose: convert a multi-row List queried from the database into a hierarchical tree structure.
    /// Usage:
    ///     1. First convert the queried object List into a JSONObject List;
    ///        during conversion each JSONObject must contain [id, pid] (field names customizable) [!!must be String type!!];
    ///     2. Create the object via the constructor with the converted list; if field keys are customized, pass the field names as well;
    ///     3. Use buildTreeString() or buildTreeObject() to produce the desired result;
    /// </summary>
    public class TreeDataBuilder
    {
        /// <summary>
        /// All data collection
        /// </summary>
        private JArray Nodes { get; set; }

        /// <summary>
        /// Primary key field name in the data by default
        /// </summary>
        private readonly string idName = "id";

        /// <summary>
        /// Parent id field name in the data by default
        /// </summary>
        private readonly string pidName = "pid";

        /// <summary>
        /// Children object field name in the data by default
        /// </summary>
        private readonly string childrenName = "children";

        /// <summary>
        /// Sort field; defaults to sorting by ID
        /// </summary>
        private readonly string sortName = "id";

        /// <summary>
        /// Sort ascending by default
        /// </summary>
        private readonly bool isAsConstantsort = true;

        public TreeDataBuilder(JArray nodes)
        {
            this.Nodes = nodes;
        }

        public TreeDataBuilder(JArray nodes, string idName, string pidName, string childrenName)
        {
            this.Nodes = nodes;
            this.idName = idName;
            this.sortName = idName;  // sort field, per idName
            this.pidName = pidName;
            this.childrenName = childrenName;
        }

        /// <summary>
        /// Custom fields + sort flag
        /// </summary>
        /// <param name="nodes"></param>
        /// <param name="idName"></param>
        /// <param name="pidName"></param>
        /// <param name="childrenName"></param>
        /// <param name="sortName"></param>
        /// <param name="isAsConstantsort"></param>
        public TreeDataBuilder(JArray nodes, string idName, string pidName, string childrenName, string sortName, bool isAsConstantsort)
        {
            this.Nodes = nodes;
            this.idName = idName;
            this.pidName = pidName;
            this.childrenName = childrenName;
            this.sortName = sortName;
            this.isAsConstantsort = isAsConstantsort;
        }

        /// <summary>
        /// Build the JSON tree structure
        /// </summary>
        /// <returns></returns>
        public string BuildTreeString()
        {
            List<JObject> nodeTree = BuildTreeObject();
            return JsonConvert.SerializeObject(nodeTree);
        }

        // Build the tree structure
        public List<JObject> BuildTreeObject()
        {

            // Define the object to return
            List<JObject> resultNodes = new List<JObject>();

            // Get all root nodes (multiple roots are possible, so handle them separately)
            List<JObject> rootNodes = GetRootNodes();

            ListSort(rootNodes); // sort

            // Iterate over the root nodes
            foreach (JObject rootNode in rootNodes)
            {

                BuildChildNodes(rootNode); // recursively find and set child nodes

                resultNodes.Add(rootNode); // add to the result
            }
            return resultNodes;
        }

        /// <summary>
        /// Recursively find and assign child nodes
        /// </summary>
        /// <param name="node"></param>
        private void BuildChildNodes(JObject node)
        {
            List<JObject> children = GetChildNodes(node);
            if (children.Count > 0)
            {
                foreach (JObject child in children)
                {
                    BuildChildNodes(child);
                }

                ListSort(children); // sort
                node.Add(childrenName, JArray.FromObject(children));
            }
        }

        /// <summary>
        /// Find the child nodes of the current node
        /// </summary>
        /// <param name="currentNode"></param>
        /// <returns></returns>
        private List<JObject> GetChildNodes(JObject currentNode)
        {
            List<JObject> childNodes = new List<JObject>();
            foreach (JObject n in Nodes.Cast<JObject>())
            {
                if (currentNode[idName].Equals(n[pidName]))
                {
                    childNodes.Add(n);
                }
            }
            return childNodes;
        }

        /// <summary>
        /// Determine whether the node is a root node
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private bool IsRootNode(JObject node)
        {
            bool isRootNode = true;
            foreach (JObject n in Nodes.Cast<JObject>())
            {
                if (node[pidName] != null && node[pidName].Equals(n[idName]))
                {
                    isRootNode = false;
                    break;
                }
            }
            return isRootNode;
        }

        /// <summary>
        /// Get all root nodes in the collection
        /// </summary>
        /// <returns></returns>
        private List<JObject> GetRootNodes()
        {
            List<JObject> rootNodes = new List<JObject>();
            foreach (JObject n in Nodes.Cast<JObject>())
            {
                if (IsRootNode(n))
                {
                    rootNodes.Add(n);
                }
            }
            return rootNodes;
        }

        /// <summary>
        /// Sort the list
        /// </summary>
        /// <param name="list"></param>
        private void ListSort(List<JObject> list)
        {
            list.Sort((o1, o2) =>
            {
                int result = 0;
                var o1v = o1.Value<string>(sortName);
                var o2v = o2.Value<string>(sortName);
                //if (o1v.All(char.IsDigit))
                //if(Regex.IsMatch(o1v, @"^[0-9]+$"))
                if (Int32.TryParse(o1v, out int _))
                {
                    result = Convert.ToInt32(o1v).CompareTo(Convert.ToInt32(o2v));
                }
                else if (o1v is not null)
                {
                    result = o1v.CompareTo(o2v);
                }

                if (!isAsConstantsort)
                {
                    // descending: negate the result
                    return -result;
                }

                return result;
            });
        }
    }
}
