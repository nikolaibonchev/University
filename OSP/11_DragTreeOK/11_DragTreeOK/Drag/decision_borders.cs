using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drag
{
    class decision_borders
    {

        public decision_tree[] d_border = new decision_tree[7];
        public subjects[] nodes = new subjects[8];



        public void init_subjects()
        {

            for (int index = 0; index < nodes.Length; index++)
            {
                nodes[index] = new subjects();
                nodes[index].key = index;
            }

            nodes[0].insert_name("lama");
            nodes[1].insert_name("eagle");
            nodes[2].insert_name("polar bear");
            nodes[3].insert_name("penguin");
            nodes[4].insert_name("tigеr");
            nodes[5].insert_name("elephant");
            nodes[6].insert_name("wolf");
            nodes[7].insert_name("kangaroo");

        }
        
        
        public void init_decision_borders()
        {
            int i, j;

            for (int index = 0; index < d_border.Length; index++)
            {
                d_border[index] = new decision_tree();
                d_border[index].border_key = index;
            }

            d_border[0].init_border_orientated_string("width");
            d_border[1].init_border_orientated_string("high");
            d_border[2].init_border_orientated_string("high");
            d_border[3].init_border_orientated_string("width");
            d_border[4].init_border_orientated_string("width");
            d_border[5].init_border_orientated_string("width");
            d_border[6].init_border_orientated_string("width");

            d_border[0].init_border_position_value(0);
            d_border[1].init_border_position_value(0);
            d_border[2].init_border_position_value(0);
            d_border[3].init_border_position_value(0);
            d_border[4].init_border_position_value(0);
            d_border[5].init_border_position_value(0);
            d_border[6].init_border_position_value(0);

            d_border[0].init_index_smaller_side(1);
            d_border[0].init_index_bigger_side(2);

            d_border[1].init_index_smaller_side(3);
            d_border[1].init_index_bigger_side(4);

            d_border[2].init_index_smaller_side(5);
            d_border[2].init_index_bigger_side(6);

            d_border[3].init_index_smaller_side(-1);
            d_border[3].init_index_bigger_side(-1);

            d_border[4].init_index_smaller_side(-1);
            d_border[4].init_index_bigger_side(-1);

            d_border[5].init_index_smaller_side(-1);
            d_border[5].init_index_bigger_side(-1);

            d_border[6].init_index_bigger_side(-1);
            d_border[6].init_index_smaller_side(-1);


            for (i = 0; i < d_border.Length; i++)
                for (j = 0; j < nodes.Length; j++)
                {
                    d_border[i].init_nodes_key(-1);
                    d_border[i].init_nodes_key_bigger_side(-1);
                    d_border[i].init_nodes_key_smaller_side(-1);
                }


            d_border[0].nodes_key[0] = 0;
            d_border[0].nodes_key[1] = 1;
            d_border[0].nodes_key[2] = 2;
            d_border[0].nodes_key[3] = 3;
            d_border[0].nodes_key[4] = 4;
            d_border[0].nodes_key[5] = 5;
            d_border[0].nodes_key[6] = 6;
            d_border[0].nodes_key[7] = 7;


            d_border[0].init_br_nodes(8);
            d_border[1].init_br_nodes(4);
            d_border[2].init_br_nodes(4);
            d_border[3].init_br_nodes(2);
            d_border[4].init_br_nodes(2);
            d_border[5].init_br_nodes(2);
            d_border[6].init_br_nodes(2);
        }


        public void sort_nodes(int border_number)
        {
            int i, j, temp;

            for (i = 1; i <= d_border[border_number].br_nodes - 1; i++)
                for (j = d_border[border_number].br_nodes - 1; j >= i; j--)
                    if (d_border[border_number].border_orientated_string == "width")
                    {
                        if (nodes[d_border[border_number].nodes_key[j - 1]].width > nodes[d_border[border_number].nodes_key[j]].width)
                        {
                            temp = d_border[border_number].nodes_key[j - 1];
                            d_border[border_number].nodes_key[j - 1] = d_border[border_number].nodes_key[j];
                            d_border[border_number].nodes_key[j] = temp;
                        }
                    }
                    else if (d_border[border_number].border_orientated_string == "high")
                    {
                        if (nodes[d_border[border_number].nodes_key[j - 1]].high > nodes[d_border[border_number].nodes_key[j]].high)
                        {
                            temp = d_border[border_number].nodes_key[j - 1];
                            d_border[border_number].nodes_key[j - 1] = d_border[border_number].nodes_key[j];
                            d_border[border_number].nodes_key[j] = temp;
                        }
                    }

        }


        public string calculate_border_position_value(int border_number)
        {
            int half_number_of_nodes;


            half_number_of_nodes = d_border[border_number].br_nodes / 2;

            if (d_border[border_number].border_orientated_string == "width")
                d_border[border_number].border_position_value = (nodes[d_border[border_number].nodes_key[half_number_of_nodes - 1]].width + nodes[d_border[border_number].nodes_key[half_number_of_nodes]].width) / 2;
            else if (d_border[border_number].border_orientated_string == "high")
                d_border[border_number].border_position_value = ((nodes[d_border[border_number].nodes_key[half_number_of_nodes - 1]].high + nodes[d_border[border_number].nodes_key[half_number_of_nodes]].high)) / 2;


            return( Convert.ToString(d_border[border_number].border_position_value)+ " , " + Convert.ToString(border_number));
            
        }

        public void d_border_next_nodes(int border_number)
        {

            int i, j = 0, half_number_of_nodes;

            half_number_of_nodes = d_border[border_number].br_nodes / 2;

            for (i = 0; i < half_number_of_nodes; i++)
            {
                d_border[border_number].nodes_key_smaller_side[i] = d_border[border_number].nodes_key[i];

                if (d_border[border_number].index_smaller_side > -1)
                    d_border[d_border[border_number].index_smaller_side].nodes_key[i] = d_border[border_number].nodes_key[i];


            }


            for (i = half_number_of_nodes; i < d_border[border_number].br_nodes; i++)
            {

                d_border[border_number].nodes_key_bigger_side[j] = d_border[border_number].nodes_key[i];

                if (d_border[border_number].index_bigger_side > -1)
                    d_border[d_border[border_number].index_bigger_side].nodes_key[j] = d_border[border_number].nodes_key[i];


                j++;

            }

        }






       
    }
}
