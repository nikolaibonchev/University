using Drag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drag
{
   
        public class decision_tree
        {
            public int border_key;
            public string border_orientated_string;
            public double border_position_value;
            public int index_bigger_side;
            public int index_smaller_side;
            public int[] nodes_key = new int[8];
            public int[] nodes_key_bigger_side = new int[8];
            public int[] nodes_key_smaller_side = new int[8];
            public int br_nodes;
            public int indexK;
            public int indexB;
            public int indexS;


            public void init_nodes_key(int nk)
            {
                nodes_key[indexK++] = nk;
            }

            public void init_nodes_key_bigger_side(int nkbs)
            {
                nodes_key_bigger_side[indexB++] = nkbs;
            }

            public void init_nodes_key_smaller_side(int nkss)
            {
                nodes_key_smaller_side[indexS++] = nkss;
            }


            public void init_border_orientated_string(string bos)
            {
                border_orientated_string = bos;
            }

            public void init_border_position_value(int bpv)
            {
                border_position_value = bpv;
            }

            public void init_index_smaller_side(int iss)
            {
                index_smaller_side = iss;
            }

            public void init_index_bigger_side(int ibs)
            {
                index_bigger_side = ibs;
            }

            public void init_br_nodes(int ibn)
            {

                br_nodes = ibn;
            }

        }
}
    

